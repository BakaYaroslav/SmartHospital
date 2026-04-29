using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHospital
{
    public interface ITreatable
    {
        public void Diagnose();
        public void Treat();
        public void GetStatus();
    }
}
