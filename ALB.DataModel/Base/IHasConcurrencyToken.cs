using System;
using System.Collections.Generic;
using System.Text;

namespace ALB.DataModel.Base
{
    internal interface IHasConcurrencyToken
    {

        public uint Xmin { get; set; }
    }
}
