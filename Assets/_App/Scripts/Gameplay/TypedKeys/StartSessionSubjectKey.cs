using R3;
using AncientLoot.Shared.Keys;

namespace AncientLoot.TypedKeys
{
    public class StartSessionSubjectKey : TypedKey<Subject<Unit>>
    {
        public StartSessionSubjectKey(Subject<Unit> value) : base(value)
        {
        }
    }
}