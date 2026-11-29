using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace MyMvvmApp.Services
{
    public interface IDialogService
    {
        Task<bool> ShowRegisterDialogAsync();
    }
}
