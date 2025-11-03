// File: CMS.Application.DTOs.Clearance.Commands/UpdateClearanceStatusCommand.cs

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Application.DTOs.ClearanceApplications
{
    public class UpdateClearanceStatusCommand
    {
        public int ApplicationId { get; set; }
        public string Department { get; set; } 
        public string Status { get; set; }     
    }
}