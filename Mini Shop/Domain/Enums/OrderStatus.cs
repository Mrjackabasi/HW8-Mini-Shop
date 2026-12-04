using System;
using System.Collections.Generic;
using System.Text;

namespace Mini_Shop.Domain.Enums
{
    public enum OrderStatus
    {
        PendingPayment,
        Processing,
        Shipped,
        Cancelled
    }
}

