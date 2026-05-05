using System;
using System.Collections.Generic;
using System.Text;

namespace Sube1.EmlakciLib
{
    public class SatilikEv : Ev
    {
        public int Satisfiyat { get; set; }
        public SatilikEv()
        { }

        public new string EvBilgileri()
        {
            return $"{base.EvBilgileri()}\nSatış Fiyatı:{this.Satisfiyat}";
        }
        public SatilikEv(int odasayisi, int katno, string semt, double alan, int fiyat) : base(odasayisi, katno, semt, alan)
        {
            this.Satisfiyat = (int)fiyat;
        }
    }
}

//internal: Aynı namespace içerisindeki diğer classlardan erişilebilir üyeler tanımlamak için kullanılır.

//Name Hiding:Türeyen class içerisinde, base classtaki ile aynı isimli bir üye tanımlanırsa, türeyen class referansı ile artık base classtaki üyeye erişilemez. Base classtaki üye gizlenir.