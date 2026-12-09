using R3;
using JustUseMe.Shared.Keys;

namespace JustUseMe.TypedKeys
{
    public class StartSessionSubjectKey : TypedKey<Subject<Unit>>
    {
        public StartSessionSubjectKey(Subject<Unit> value) : base(value)
        {
        }
    }
}