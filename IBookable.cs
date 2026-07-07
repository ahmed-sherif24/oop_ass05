using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_ass05
{
    public interface IBookable
    {
        bool Book();
        bool Cancel();
    }
}
