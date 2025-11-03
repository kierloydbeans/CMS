using CMS.Application.DTOs.ClearanceApplications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Application.Features.Clearance
{
    public interface ISubmitClearanceApplicationService
    {
        // submit form
        Task<int> SubmitAsync(SubmitClearanceApplicationCommand command);
    }
}
