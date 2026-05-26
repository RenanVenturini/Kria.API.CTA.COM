using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kria.Api.Cta.Com.LIB.Entidades.Dto;

public sealed class FeatureFlags
{
    public bool EnableDbTest { get; init; }
    public string? HealthKey { get; init; }
}
