#!/usr/bin/env python3
"""
PR Scoring System for User Document Background Processing Challenge

This script analyzes pull requests and assigns scores based on the evaluation criteria:
- Correctness (40%)
- Code Quality (25%)
- Retry Logic (10%)
- API & Observability (10%)
- Documentation (5%)
- Early Submission (5%)
"""

import json
import subprocess
import sys
from datetime import datetime, timezone
from typing import Dict, List, Tuple
import re

# Evaluation weights
WEIGHTS = {
    "correctness": 0.40,
    "code_quality": 0.25,
    "retry_logic": 0.10,
    "api_observability": 0.10,
    "documentation": 0.05,
    "early_submission": 0.05
}

# PR details from GitHub API
PRS = [
    {"number": 1, "user": "KevinMKM", "created_at": "2025-12-01T06:46:36Z", "sha": "619cf58fe32ad0052a5b16be13e62447a0288e06"},
    {"number": 2, "user": "ShahramAfshar", "created_at": "2025-12-02T07:03:15Z", "sha": "1366a8995023143b4749b027390e1db70f9ac6b3"},
    {"number": 3, "user": "Saffarnejad", "created_at": "2025-12-02T09:43:37Z", "sha": "115a7bdf9796acd1e50c3ad1c0356d16b37ab813"},
    {"number": 4, "user": "arash-mosavi", "created_at": "2025-12-02T18:32:01Z", "sha": "5054b45c35d3993db64f18662d39f311ceb16ef9"},
    {"number": 5, "user": "parsapanahpoor", "created_at": "2025-12-03T19:57:40Z", "sha": "3b573e82316da0c922c13e4336d18057fb4fa59a"},
    {"number": 6, "user": "Saeed-Abbasi1992", "created_at": "2025-12-05T13:55:54Z", "sha": "45a5a89310eb4905bdf305d9f59fda7d9ce7416b"},
    {"number": 7, "user": "habib-asgharzade", "created_at": "2025-12-07T10:30:39Z", "sha": "d68ae05882b137820aad73535df68f3b4d7a81c8"},
]

from datetime import timezone
DEADLINE = datetime.fromisoformat("2025-12-07T23:59:59+00:00")
START_DATE = datetime.fromisoformat("2025-11-30T00:00:00+00:00")


def fetch_pr_files(pr_number: int, sha: str) -> List[str]:
    """Fetch the list of files changed in a PR."""
    try:
        result = subprocess.run(
            ["git", "diff", "--name-only", "4d77793f7f421804a451c325cca3ba8a3dc8733f", sha],
            capture_output=True,
            text=True,
            check=True
        )
        return result.stdout.strip().split('\n') if result.stdout.strip() else []
    except subprocess.CalledProcessError:
        return []


def fetch_pr_diff(pr_number: int, sha: str) -> str:
    """Fetch the full diff of a PR."""
    try:
        result = subprocess.run(
            ["git", "diff", "4d77793f7f421804a451c325cca3ba8a3dc8733f", sha],
            capture_output=True,
            text=True,
            check=True
        )
        return result.stdout
    except subprocess.CalledProcessError:
        return ""


def analyze_correctness(files: List[str], diff: str, pr_number: int) -> Tuple[float, str]:
    """
    Analyze correctness (40% weight).
    Checks for:
    - User registration API endpoint
    - Background job implementation (Hangfire, Quartz, etc.)
    - Delayed job for document processing (30s)
    - Welcome message job
    - Completion message job
    - Nightly cleanup job (cron job)
    - File upload handling
    - Database/storage implementation
    """
    score = 0.0
    reasons = []
    
    # Check for C# project structure
    has_csproj = any('.csproj' in f for f in files)
    if has_csproj:
        score += 5.0
        reasons.append("✓ Has C# project structure")
    else:
        reasons.append("✗ Missing C# project structure")
    
    # Check for API controller/endpoint
    has_controller = any(('Controller' in f or 'controller' in f.lower()) and '.cs' in f for f in files)
    if has_controller or 'MapPost' in diff or 'POST' in diff or '[HttpPost]' in diff:
        score += 10.0
        reasons.append("✓ Has API endpoint implementation")
    else:
        reasons.append("✗ Missing API endpoint")
    
    # Check for Hangfire or job processing library
    if 'Hangfire' in diff or 'Quartz' in diff or 'BackgroundService' in diff:
        score += 10.0
        reasons.append("✓ Uses background job library")
    else:
        reasons.append("✗ Missing background job library")
    
    # Check for delayed job (30s)
    if 'Schedule' in diff or 'Delay' in diff or 'TimeSpan' in diff or '30' in diff:
        score += 5.0
        reasons.append("✓ Has delayed job implementation")
    else:
        reasons.append("✗ Missing delayed job implementation")
    
    # Check for recurring/cron job
    if 'Recurring' in diff or 'Cron' in diff or '0 0 * * *' in diff:
        score += 5.0
        reasons.append("✓ Has recurring/nightly cleanup job")
    else:
        reasons.append("✗ Missing recurring job")
    
    # Check for file handling
    if 'IFormFile' in diff or 'Upload' in diff or 'File' in diff:
        score += 3.0
        reasons.append("✓ Has file upload handling")
    else:
        reasons.append("✗ Missing file upload handling")
    
    # Check for database/storage
    if 'DbContext' in diff or 'Database' in diff or 'Repository' in diff or 'Entity' in diff:
        score += 2.0
        reasons.append("✓ Has data persistence")
    else:
        reasons.append("✗ Missing data persistence")
    
    return min(score, 40.0), "\n    ".join(reasons)


def analyze_code_quality(files: List[str], diff: str) -> Tuple[float, str]:
    """
    Analyze code quality (25% weight).
    Checks for:
    - Clean architecture/separation of concerns
    - Proper error handling
    - Dependency injection
    - Configuration management
    - Logging
    - Tests
    """
    score = 0.0
    reasons = []
    
    # Check for layered architecture
    has_services = any('Service' in f and '.cs' in f for f in files)
    has_models = any('Model' in f or 'Entity' in f or 'Domain' in f for f in files)
    if has_services or has_models:
        score += 5.0
        reasons.append("✓ Has layered architecture")
    else:
        reasons.append("✗ Poor architecture")
    
    # Check for dependency injection
    if 'AddScoped' in diff or 'AddSingleton' in diff or 'AddTransient' in diff or 'IServiceCollection' in diff:
        score += 4.0
        reasons.append("✓ Uses dependency injection")
    else:
        reasons.append("✗ Missing dependency injection")
    
    # Check for error handling
    if 'try' in diff and 'catch' in diff:
        score += 3.0
        reasons.append("✓ Has error handling")
    else:
        reasons.append("✗ Limited error handling")
    
    # Check for logging
    if 'ILogger' in diff or 'Log' in diff or 'Serilog' in diff:
        score += 3.0
        reasons.append("✓ Has logging")
    else:
        reasons.append("✗ Missing logging")
    
    # Check for configuration
    if 'appsettings' in ' '.join(files) or 'IConfiguration' in diff or 'IOptions' in diff:
        score += 3.0
        reasons.append("✓ Has configuration management")
    else:
        reasons.append("✗ Missing configuration")
    
    # Check for tests
    has_tests = any('Test' in f for f in files)
    if has_tests:
        score += 5.0
        reasons.append("✓ Has unit tests")
    else:
        reasons.append("✗ Missing tests")
    
    # Code cleanliness (subjective based on patterns)
    if 'async' in diff and 'await' in diff:
        score += 2.0
        reasons.append("✓ Uses async/await")
    
    return min(score, 25.0), "\n    ".join(reasons)


def analyze_retry_logic(diff: str) -> Tuple[float, str]:
    """
    Analyze retry logic (10% weight).
    Checks for:
    - Retry policy implementation
    - Proper retry intervals (5 min, 10 min)
    - Max retry attempts (2)
    """
    score = 0.0
    reasons = []
    
    # Check for retry implementation
    if 'Retry' in diff or 'AutomaticRetry' in diff:
        score += 5.0
        reasons.append("✓ Has retry mechanism")
    else:
        reasons.append("✗ Missing retry mechanism")
    
    # Check for retry configuration
    if '5' in diff and ('minute' in diff.lower() or 'min' in diff.lower()):
        score += 2.5
        reasons.append("✓ Has 5-minute retry interval")
    
    if '10' in diff and ('minute' in diff.lower() or 'min' in diff.lower()):
        score += 2.5
        reasons.append("✓ Has 10-minute retry interval")
    
    return min(score, 10.0), "\n    ".join(reasons)


def analyze_api_observability(files: List[str], diff: str) -> Tuple[float, str]:
    """
    Analyze API & Observability (10% weight).
    Checks for:
    - Proper HTTP responses
    - Status codes
    - API documentation (Swagger)
    - Health checks
    - Monitoring/telemetry
    """
    score = 0.0
    reasons = []
    
    # Check for proper API responses
    if 'IActionResult' in diff or 'ActionResult' in diff or 'Results.' in diff:
        score += 3.0
        reasons.append("✓ Uses proper API responses")
    else:
        reasons.append("✗ Missing proper API responses")
    
    # Check for Swagger/API documentation
    if 'Swagger' in diff or 'OpenApi' in diff or 'AddSwaggerGen' in diff:
        score += 3.0
        reasons.append("✓ Has API documentation")
    else:
        reasons.append("✗ Missing API documentation")
    
    # Check for health checks
    if 'HealthCheck' in diff or 'MapHealthChecks' in diff:
        score += 2.0
        reasons.append("✓ Has health checks")
    else:
        reasons.append("✗ Missing health checks")
    
    # Check for logging/monitoring
    if 'ILogger' in diff or 'Serilog' in diff or 'ApplicationInsights' in diff:
        score += 2.0
        reasons.append("✓ Has observability")
    else:
        reasons.append("✗ Limited observability")
    
    return min(score, 10.0), "\n    ".join(reasons)


def analyze_documentation(files: List[str], diff: str) -> Tuple[float, str]:
    """
    Analyze documentation (5% weight).
    Checks for:
    - README in solution folder
    - Code comments
    - Setup instructions
    """
    score = 0.0
    reasons = []
    
    # Check for README
    has_readme = any('README' in f.upper() for f in files)
    if has_readme:
        score += 3.0
        reasons.append("✓ Has README documentation")
    else:
        reasons.append("✗ Missing README")
    
    # Check for code comments (basic heuristic)
    comment_count = diff.count('//') + diff.count('/*') + diff.count('///')
    if comment_count > 20:
        score += 2.0
        reasons.append("✓ Has code comments")
    elif comment_count > 0:
        score += 1.0
        reasons.append("~ Has some code comments")
    else:
        reasons.append("✗ Missing code comments")
    
    return min(score, 5.0), "\n    ".join(reasons)


def calculate_early_submission_score(created_at: str) -> Tuple[float, str]:
    """
    Calculate early submission bonus (5% weight).
    Earlier submissions get higher scores.
    """
    submission_date = datetime.fromisoformat(created_at.replace('Z', '+00:00'))
    
    # Calculate days before deadline
    days_before_deadline = (DEADLINE - submission_date).total_seconds() / 86400
    
    if days_before_deadline >= 6:
        score = 5.0
        reason = f"✓ Submitted {days_before_deadline:.1f} days early (full bonus)"
    elif days_before_deadline >= 4:
        score = 4.0
        reason = f"✓ Submitted {days_before_deadline:.1f} days early"
    elif days_before_deadline >= 2:
        score = 3.0
        reason = f"✓ Submitted {days_before_deadline:.1f} days early"
    elif days_before_deadline >= 1:
        score = 2.0
        reason = f"✓ Submitted {days_before_deadline:.1f} days early"
    elif days_before_deadline > 0:
        score = 1.0
        reason = f"~ Submitted {days_before_deadline:.1f} days early"
    else:
        score = 0.0
        reason = "✗ Submitted after deadline"
    
    return score, reason


def score_pr(pr: Dict) -> Dict:
    """Score a single PR based on all criteria."""
    print(f"Analyzing PR #{pr['number']} by {pr['user']}...")
    
    # Fetch PR files and diff
    files = fetch_pr_files(pr['number'], pr['sha'])
    diff = fetch_pr_diff(pr['number'], pr['sha'])
    
    # Analyze each criterion
    correctness_score, correctness_reasons = analyze_correctness(files, diff, pr['number'])
    quality_score, quality_reasons = analyze_code_quality(files, diff)
    retry_score, retry_reasons = analyze_retry_logic(diff)
    api_score, api_reasons = analyze_api_observability(files, diff)
    doc_score, doc_reasons = analyze_documentation(files, diff)
    early_score, early_reason = calculate_early_submission_score(pr['created_at'])
    
    total_score = (
        correctness_score +
        quality_score +
        retry_score +
        api_score +
        doc_score +
        early_score
    )
    
    return {
        "pr_number": pr['number'],
        "user": pr['user'],
        "created_at": pr['created_at'],
        "total_score": round(total_score, 2),
        "breakdown": {
            "correctness": {
                "score": correctness_score,
                "max": 40.0,
                "reasons": correctness_reasons
            },
            "code_quality": {
                "score": quality_score,
                "max": 25.0,
                "reasons": quality_reasons
            },
            "retry_logic": {
                "score": retry_score,
                "max": 10.0,
                "reasons": retry_reasons
            },
            "api_observability": {
                "score": api_score,
                "max": 10.0,
                "reasons": api_reasons
            },
            "documentation": {
                "score": doc_score,
                "max": 5.0,
                "reasons": doc_reasons
            },
            "early_submission": {
                "score": early_score,
                "max": 5.0,
                "reasons": early_reason
            }
        },
        "files_changed": len(files)
    }


def main():
    """Main function to score all PRs and generate report."""
    print("=" * 80)
    print("PR Scoring System - User Document Background Processing Challenge")
    print("=" * 80)
    print()
    
    results = []
    for pr in PRS:
        result = score_pr(pr)
        results.append(result)
        print(f"  Score: {result['total_score']}/100")
        print()
    
    # Sort by score (descending)
    results.sort(key=lambda x: x['total_score'], reverse=True)
    
    # Generate report
    print("\n" + "=" * 80)
    print("FINAL RANKINGS")
    print("=" * 80)
    print()
    
    for i, result in enumerate(results, 1):
        medal = "🥇" if i == 1 else "🥈" if i == 2 else "🥉" if i == 3 else f"{i}."
        print(f"{medal} PR #{result['pr_number']} - {result['user']}")
        print(f"   Total Score: {result['total_score']}/100")
        print()
    
    # Save detailed report
    with open('pr_scoring_report.json', 'w') as f:
        json.dump(results, f, indent=2)
    
    print("\nDetailed report saved to pr_scoring_report.json")
    
    # Generate markdown report
    generate_markdown_report(results)
    
    return results


def generate_markdown_report(results: List[Dict]):
    """Generate a detailed markdown report."""
    report = []
    report.append("# PR Scoring Report - User Document Background Processing Challenge\n")
    report.append(f"**Generated:** {datetime.now().isoformat()}\n\n")
    
    report.append("## 🏆 Top 3 Winners\n\n")
    for i in range(min(3, len(results))):
        result = results[i]
        medal = "🥇 1st Place" if i == 0 else "🥈 2nd Place" if i == 1 else "🥉 3rd Place"
        report.append(f"### {medal}\n")
        report.append(f"**PR #{result['pr_number']}** by **{result['user']}**\n")
        report.append(f"**Total Score:** {result['total_score']}/100\n\n")
    
    report.append("\n## 📊 Complete Rankings\n\n")
    report.append("| Rank | PR # | User | Score | Correctness | Quality | Retry | API | Docs | Early |\n")
    report.append("|------|------|------|-------|-------------|---------|-------|-----|------|-------|\n")
    
    for i, result in enumerate(results, 1):
        b = result['breakdown']
        report.append(
            f"| {i} | #{result['pr_number']} | {result['user']} | "
            f"{result['total_score']}/100 | "
            f"{b['correctness']['score']}/40 | "
            f"{b['code_quality']['score']}/25 | "
            f"{b['retry_logic']['score']}/10 | "
            f"{b['api_observability']['score']}/10 | "
            f"{b['documentation']['score']}/5 | "
            f"{b['early_submission']['score']}/5 |\n"
        )
    
    report.append("\n## 📝 Detailed Analysis\n\n")
    
    for i, result in enumerate(results, 1):
        report.append(f"### {i}. PR #{result['pr_number']} - {result['user']}\n\n")
        report.append(f"**Total Score:** {result['total_score']}/100\n\n")
        
        for criterion, data in result['breakdown'].items():
            title = criterion.replace('_', ' ').title()
            report.append(f"#### {title} ({data['score']}/{data['max']})\n")
            report.append(f"```\n{data['reasons']}\n```\n\n")
    
    report.append("\n## 📋 Evaluation Criteria\n\n")
    report.append("| Criterion | Weight |\n")
    report.append("|-----------|--------|\n")
    report.append("| Correctness | 40% |\n")
    report.append("| Code Quality | 25% |\n")
    report.append("| Retry Logic | 10% |\n")
    report.append("| API & Observability | 10% |\n")
    report.append("| Documentation | 5% |\n")
    report.append("| Early Submission | 5% |\n")
    
    with open('PR_SCORING_REPORT.md', 'w') as f:
        f.writelines(report)
    
    print("Markdown report saved to PR_SCORING_REPORT.md")


if __name__ == "__main__":
    main()
