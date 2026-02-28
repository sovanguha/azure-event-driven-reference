using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedKernel.Observability;

public static class Correlation
{
    public static string NewId() => Guid.NewGuid().ToString("N");
}
