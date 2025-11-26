using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace eots.bepinex.mod.Managers
{
    public interface ICreativeProcess
    {
        void Execute(Transform playerTransform, int actionID);
    }



}
