
using System;

public static class FactExtensions
{
    // Using FactExists here becauase you can have the same key with different values.
    public static Criterion FactExists(RuleKey key, object value)
        => Criterion.Create($"{key} == {value}", facts => Criterion.FactExists(facts, key, value));

    public static Criterion FactIsTrue(RuleKey key)
        => Criterion.Create($"{key} == true", facts => Criterion.FactExists(facts, key, true));

    public static Criterion FactIsFalse(RuleKey key)
        => Criterion.Create($"{key} == true", facts => Criterion.FactExists(facts, key, false));

    public static Criterion FactNotExists(RuleKey key, object value)
        => Criterion.Create($"{key} == {value}", facts => Criterion.FactDoesNotExist(facts, key, value));

    public static Criterion FactKeyNotSet(RuleKey key)
        => Criterion.Create($"{key} is not set", facts => Criterion.FactKeyNotSet(facts, key));

    public static Criterion FactGreaterThan<T>(RuleKey key, T value) where T : IComparable
    => Criterion.Create($"{key} > {value}", facts => Criterion.FactValueGreaterThan(facts, key, value));

    public static Criterion FactLessThan<T>(RuleKey key, T value) where T : IComparable
        => Criterion.Create($"{key} < {value}", facts => Criterion.FactValueLessThan(facts, key, value));
}
