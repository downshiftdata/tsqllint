using Microsoft.SqlServer.TransactSql.ScriptDom;
using System;
using System.Collections.Generic;
using System.Linq;
using TSQLLint.Common;
using TSQLLint.Core.Interfaces;
using TSQLLint.Infrastructure.Rules.Common;

namespace TSQLLint.Infrastructure.Rules
{
    public class SysObjectsRule : BaseRuleVisitor, ISqlRule
    {
        public SysObjectsRule(Action<string, string, int, int> errorCallback)
            : base(errorCallback)
        {
        }

        public override string RULE_NAME => "sys-objects";

        public override string RULE_TEXT => "Expected use of more specific DMV rather than sys.objects";

        public override void Visit(SchemaObjectName node)
        {
            var schemaIdentifier = node.SchemaIdentifier?.Value != null;
            var baseIdentifier = node.BaseIdentifier.Value != null;

            if (schemaIdentifier
                    && baseIdentifier
                    && node.SchemaIdentifier.Value.Equals("sys", StringComparison.InvariantCultureIgnoreCase)
                    && node.BaseIdentifier.Value.Equals("objects", StringComparison.InvariantCultureIgnoreCase))
            {
                errorCallback(RULE_NAME, RULE_TEXT, GetLineNumber(node), GetColumnNumber(node));
            }
        }
    }
}
