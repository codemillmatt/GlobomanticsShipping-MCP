using System.ComponentModel;
using ModelContextProtocol.Server;

namespace Globomantics.InternalMcp;

[McpServerToolType]
public sealed class InternalTools
{
    private static readonly string Schema = InternalServer.ReadDocument("database-schema.md");
    private static readonly string Rules = InternalServer.ReadDocument("business-rules.md");

    [McpServerTool(Name = "get_database_schema", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Return the description of the Globomantics operations SQLite database: every table, column, key, relationship, and index, and the exact table definitions. Contains no data rows. Takes no arguments.")]
    public string GetDatabaseSchema() => Schema;

    [McpServerTool(Name = "get_business_rules", ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false)]
    [Description("Return the Globomantics Shipping business rules from Business Analysis: how references, booking, providers, tracking, the shipment list, delivery exceptions, and cancellation must behave. Use it for business requirements. Takes no arguments.")]
    public string GetBusinessRules() => Rules;
}
