using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable
namespace SumaqAgro.Platform.Migrations;
public partial class FarmingParityAlignment : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<long>("cooperative_id", "field_plots", type: "bigint", nullable: true);
        migrationBuilder.AddColumn<long>("cooperative_member_id", "field_plots", type: "bigint", nullable: true);
        // Keep every original JSON document, including values outside the new typed contract.
        migrationBuilder.RenameTable("campaign_ledgers", newName: "campaign_ledger_legacy_backups");
        migrationBuilder.Sql("ALTER TABLE campaign_ledger_legacy_backups DROP FOREIGN KEY f_k_campaign_ledgers__crop_campaign_campaign_id;");
        migrationBuilder.Sql("""
            CREATE TABLE campaign_ledgers (
                id bigint NOT NULL AUTO_INCREMENT,
                crop_campaign_id bigint NOT NULL,
                yield_unit varchar(20) NOT NULL,
                expected_yield decimal(12,2) NOT NULL,
                actual_yield decimal(12,2) NULL,
                frozen tinyint(1) NOT NULL,
                currency varchar(3) NOT NULL,
                version char(36) NOT NULL,
                PRIMARY KEY (id),
                UNIQUE KEY i_x_campaign_ledgers_crop_campaign_id (crop_campaign_id),
                CONSTRAINT f_k_campaign_ledgers__crop_campaign_crop_campaign_id FOREIGN KEY (crop_campaign_id) REFERENCES crop_campaigns(id) ON DELETE CASCADE
            ) CHARACTER SET utf8mb4;
            """);
        migrationBuilder.Sql("""
            INSERT INTO campaign_ledgers (id, crop_campaign_id, yield_unit, expected_yield, actual_yield, frozen, currency, version)
            SELECT b.campaign_id, b.campaign_id,
                COALESCE(NULLIF(JSON_UNQUOTE(JSON_EXTRACT(b.payload, '$.yieldUnit')), 'null'), CASE WHEN c.crop_type = 'SPECIALTY_COFFEE' THEN 'SACK' ELSE 'QUINTAL' END),
                COALESCE(CAST(NULLIF(JSON_UNQUOTE(JSON_EXTRACT(b.payload, '$.expectedYield')), 'null') AS DECIMAL(12,2)), 0),
                CAST(NULLIF(JSON_UNQUOTE(JSON_EXTRACT(b.payload, '$.actualYield')), 'null') AS DECIMAL(12,2)),
                CASE WHEN c.status = 'FINISHED' OR JSON_UNQUOTE(JSON_EXTRACT(b.payload, '$.frozen')) = 'true' THEN 1 ELSE 0 END,
                'PEN', b.version
            FROM campaign_ledger_legacy_backups b JOIN crop_campaigns c ON c.id = b.campaign_id;
            """);
        migrationBuilder.Sql("""
            CREATE TABLE expense_entries (
                id bigint NOT NULL AUTO_INCREMENT,
                category varchar(20) NOT NULL,
                description varchar(120) NOT NULL,
                quantity decimal(12,2) NOT NULL,
                unit_price decimal(12,2) NOT NULL,
                expense_date date NOT NULL,
                notes longtext NULL,
                client_sync_id varchar(64) NULL,
                campaign_ledger_id bigint NOT NULL,
                PRIMARY KEY (id),
                KEY i_x_expense_entries_campaign_ledger_id (campaign_ledger_id),
                CONSTRAINT f_k_expense_entries_campaign_ledgers_campaign_ledger_id FOREIGN KEY (campaign_ledger_id) REFERENCES campaign_ledgers(id) ON DELETE CASCADE
            ) CHARACTER SET utf8mb4;
            """);
        migrationBuilder.Sql("""
            INSERT INTO expense_entries (category, description, quantity, unit_price, expense_date, notes, client_sync_id, campaign_ledger_id)
            SELECT e.category, e.description, e.quantity, e.unit_price, e.expense_date, e.notes, e.client_sync_id, b.campaign_id
            FROM campaign_ledger_legacy_backups b
            JOIN JSON_TABLE(b.payload, '$.entries[*]' COLUMNS (
                category varchar(20) PATH '$.category' ERROR ON ERROR,
                description varchar(120) PATH '$.description' ERROR ON ERROR,
                quantity decimal(12,2) PATH '$.quantity' ERROR ON ERROR,
                unit_price decimal(12,2) PATH '$.unitPrice' ERROR ON ERROR,
                expense_date date PATH '$.expenseDate' ERROR ON ERROR,
                notes text PATH '$.notes' NULL ON EMPTY,
                client_sync_id varchar(64) PATH '$.clientSyncId' NULL ON EMPTY
            )) e ON TRUE;
            """);
        // Existing campaigns also receive the start policy, without duplicating migrated ledgers.
        migrationBuilder.Sql("""
            INSERT INTO campaign_ledgers (crop_campaign_id, yield_unit, expected_yield, actual_yield, frozen, currency, version)
            SELECT c.id, CASE WHEN c.crop_type = 'SPECIALTY_COFFEE' THEN 'SACK' ELSE 'QUINTAL' END,
                0, NULL, CASE WHEN c.status = 'FINISHED' THEN 1 ELSE 0 END, 'PEN', UUID()
            FROM crop_campaigns c LEFT JOIN campaign_ledgers l ON l.crop_campaign_id = c.id WHERE l.id IS NULL;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Archive post-upgrade state rather than destroying expenses or cooperative assignments.
        migrationBuilder.Sql("CREATE TABLE farming_parity_rollback_plots AS SELECT id, cooperative_id, cooperative_member_id FROM field_plots;");
        migrationBuilder.RenameTable("expense_entries", newName: "farming_parity_rollback_expenses");
        migrationBuilder.RenameTable("campaign_ledgers", newName: "farming_parity_rollback_ledgers");
        migrationBuilder.Sql("ALTER TABLE farming_parity_rollback_expenses DROP FOREIGN KEY f_k_expense_entries_campaign_ledgers_campaign_ledger_id;");
        migrationBuilder.Sql("ALTER TABLE farming_parity_rollback_ledgers DROP FOREIGN KEY f_k_campaign_ledgers__crop_campaign_crop_campaign_id;");
        migrationBuilder.RenameTable("campaign_ledger_legacy_backups", newName: "campaign_ledgers");
        migrationBuilder.AddForeignKey("f_k_campaign_ledgers__crop_campaign_campaign_id", "campaign_ledgers", "campaign_id", "crop_campaigns", principalColumn: "id", onDelete: ReferentialAction.Cascade);
        migrationBuilder.DropColumn("cooperative_id", "field_plots");
        migrationBuilder.DropColumn("cooperative_member_id", "field_plots");
    }
}
