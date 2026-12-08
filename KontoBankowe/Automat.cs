using System;
using System.Collections.Generic;
using System.Text;

namespace KontoBankowe
{
    internal abstract class Automat
    {
        protected abstract string Nazwa { get; }
        private readonly decimal[] _przyjmowaneMonety = new decimal[] { 0.5m, 1m, 2m, 5m, 0.20m, 0.10m };
        private int _iloscMonet;
    }
}
