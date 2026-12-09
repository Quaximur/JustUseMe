using R3;
using AncientLoot.Shared.Keys;

namespace AncientLoot.TypedKeys
{
    public class ExitGameplaySubjectKey : TypedKey<Subject<Unit>>
    {
        public ExitGameplaySubjectKey(Subject<Unit> value) : base(value)
        {
        }
    }
}