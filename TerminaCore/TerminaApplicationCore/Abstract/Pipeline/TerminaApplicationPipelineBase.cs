using System.Collections.Generic;
using TerminaCore.TerminaApplicationCore.Delegates;

namespace TerminaCore.TerminaApplicationCore.Abstract.Pipeline;

public abstract class TerminaApplicationPipelineBase
{
    public List<UpdateDelegate> UpdateCollection { get; set; } = [];
    public List<OnKeyPressDelegate> OnKeyPressCollection { get; set; } = [];
    public List<DrawDelegate> DrawCollection { get; set; } = [];
}
