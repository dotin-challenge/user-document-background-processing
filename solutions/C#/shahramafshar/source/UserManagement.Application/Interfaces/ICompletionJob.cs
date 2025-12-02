using System;
using System.Collections.Generic;
using System.Text;

namespace UserManagement.Application.Interfaces;


public interface ICompletionJob
{
	Task SendAsync(Guid userId);
}
