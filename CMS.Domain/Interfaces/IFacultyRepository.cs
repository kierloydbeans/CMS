using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS.Domain.Entities;

namespace CMS.Domain.Interfaces
{
    public interface IFacultyRepository
    {
        Task<Faculty?> GetByUsernameAsync(string username);
    }
}
