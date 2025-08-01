using System.Collections.Generic;
using NUnit.Framework;
using TSQLLint.Infrastructure.Rules;
using TSQLLint.Infrastructure.Rules.RuleViolations;

namespace TSQLLint.Tests.UnitTests.LintingRules
{
    public class SysObjectsRuleTests
    {
        private const string RuleName = "sys-objects";

        private static readonly object[] TestCases =
        {
            new object[]
            {
                "sys-objects-no-error", new List<RuleViolation>()
            },
            new object[]
            {
                "sys-objects-one-error", new List<RuleViolation>
                {
                    new RuleViolation(RuleName, 2, 23)
                }
            },
            new object[]
            {
                "sys-objects-two-errors", new List<RuleViolation>
                {
                    new RuleViolation(RuleName, 5, 18),
                    new RuleViolation(RuleName, 2, 23)
                }
            }
        };

        private static readonly object[] DynamicSqlTestCases =
        {
            new object[]
            {
                @"EXEC('SELECT object_id FROM SomeDatabase.sys.objects;');",
                new List<RuleViolation>
                {
                    new RuleViolation(RuleName, 1, 29)
                }
            },
            new object[]
            {
                @"EXEC('
                    SELECT object_id FROM SomeDatabase.sys.objects;');",
                new List<RuleViolation>
                {
                    new RuleViolation(RuleName, 2, 43)
                }
            }
        };

        [TestCaseSource(nameof(TestCases))]
        public void TestRule(string testFileName, List<RuleViolation> expectedRuleViolations)
        {
            RulesTestHelper.RunRulesTest(RuleName, testFileName, typeof(SysObjectsRule), expectedRuleViolations);
        }

        [TestCaseSource(nameof(DynamicSqlTestCases))]
        public void TestRuleWithDynamicSql(string sql, List<RuleViolation> expectedVioalations)
        {
            RulesTestHelper.RunDynamicSQLRulesTest(typeof(SysObjectsRule), sql, expectedVioalations);
        }
    }
}
