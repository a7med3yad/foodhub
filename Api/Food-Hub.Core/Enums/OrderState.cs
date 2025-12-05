using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Food_Hub.Core.Enums
{
    public enum OrderState
    {
        Pending,
        Processing,
        Completed,
        Cancelled,
        OutForDelivery
    }
}
