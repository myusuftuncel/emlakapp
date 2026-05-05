using System;
using System.Collections.Generic;
using System.Text;

namespace Sube1.EmlakciLib
{
    public class KiralikEv : Ev
    {
        public double Kira { get; set; }
        public double Depozito { get; set; }

       
        public KiralikEv() 
        { 

        }

        public new string EvBilgileri()
        {
            return $"{base.EvBilgileri()}\nKira Fiyatı:{this.Kira}";
        }

        public KiralikEv(int odasayisi, int katno, string semt, double alan, double kira,  double depozito): base(odasayisi, katno, semt, alan)
        {

            this.Kira = (int)kira; 
            this.Depozito = (int)depozito;
        }
    }
}