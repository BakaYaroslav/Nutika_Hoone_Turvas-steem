using System;
using System.Collections.Generic;
using System.Text;

namespace Nutika_Hoone_Turvasüsteem
{
    internal interface ILukustatav
    {
        bool OnLukus { get; }
        void Lukusta();
        void Ava(string parool);
    }
}
