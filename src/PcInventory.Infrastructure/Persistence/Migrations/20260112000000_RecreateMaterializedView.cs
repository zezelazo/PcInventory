using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PcInventory.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RecreateMaterializedView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop existing materialized view if exists
            migrationBuilder.Sql("DROP MATERIALIZED VIEW IF EXISTS vw_computers_read CASCADE;");

            // Create extension for trigram search
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS pg_trgm;");

            // Create materialized view with component IDs for editing
            migrationBuilder.Sql("""
                CREATE MATERIALIZED VIEW vw_computers_read AS
                SELECT
                    c."Id",
                    c."CreatedByUserId",
                    c."CreatedAt",
                    c."CreatedBy",
                    -- Component IDs for editing
                    c."RamId",
                    c."StorageId",
                    c."ProcessorId",
                    c."GpuId",
                    c."MainBoardId",
                    c."PsuId",
                    c."WeightKg" AS "WeightValue",
                    c."WeightUnit",
                    -- Descriptions for display
                    r."Description" AS "RamDescription",
                    s."Description" AS "StorageDescription",
                    TRIM(CONCAT_WS(' ', NULLIF(p."Brand", ''), NULLIF(p."Family", ''), NULLIF(p."Model", ''), NULLIF(p."Speed", ''))) AS "ProcessorDescription",
                    TRIM(CONCAT_WS(' ', NULLIF(g."Brand", ''), NULLIF(g."Family", ''), NULLIF(g."Model", ''), g."MemoryGb"::text || ' GB')) AS "GpuDescription",
                    TRIM(CONCAT_WS(', ',
                        CASE WHEN mb."Usb3Count" > 0 THEN mb."Usb3Count"::text || ' x USB 3.0' END,
                        CASE WHEN mb."Usb2Count" > 0 THEN mb."Usb2Count"::text || ' x USB 2.0' END,
                        CASE WHEN mb."UsbCCount" > 0 THEN mb."UsbCCount"::text || ' x USB-C' END
                    )) AS "MainBoardPorts",
                    TRIM(CONCAT_WS(' ', mb."Brand", mb."Model")) AS "MainBoardDescription",
                    psu."Wattage"::text || ' W' AS "PsuDescription",
                    ROUND(c."WeightKg"::numeric, 2)::text || ' ' || c."WeightUnit" AS "WeightDescription"
                FROM "Computers" c
                INNER JOIN "Rams" r ON c."RamId" = r."Id"
                INNER JOIN "Storages" s ON c."StorageId" = s."Id"
                INNER JOIN "Processors" p ON c."ProcessorId" = p."Id"
                INNER JOIN "Gpus" g ON c."GpuId" = g."Id"
                INNER JOIN "MainBoards" mb ON c."MainBoardId" = mb."Id"
                INNER JOIN "Psus" psu ON c."PsuId" = psu."Id";
                """);

            // Create indexes
            migrationBuilder.Sql("""
                CREATE UNIQUE INDEX ix_vw_computers_read_id ON vw_computers_read ("Id");
                CREATE INDEX ix_vw_computers_read_keyset ON vw_computers_read ("CreatedAt" DESC, "Id" DESC);
                CREATE INDEX ix_vw_computers_read_user_keyset ON vw_computers_read ("CreatedByUserId", "CreatedAt" DESC, "Id" DESC);
                CREATE INDEX ix_vw_computers_read_processor_trgm ON vw_computers_read USING gin ("ProcessorDescription" gin_trgm_ops);
                CREATE INDEX ix_vw_computers_read_gpu_trgm ON vw_computers_read USING gin ("GpuDescription" gin_trgm_ops);
                CREATE INDEX ix_vw_computers_read_ram ON vw_computers_read ("RamDescription");
                CREATE INDEX ix_vw_computers_read_storage ON vw_computers_read ("StorageDescription");
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP MATERIALIZED VIEW IF EXISTS vw_computers_read CASCADE;");
        }
    }
}
