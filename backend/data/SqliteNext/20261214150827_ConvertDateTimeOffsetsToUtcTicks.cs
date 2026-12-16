using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PeluAR.Data.SqliteNext
{
    /// <inheritdoc />
    public partial class ConvertDateTimeOffsetsToUtcTicks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE time_offs SET start_at = CAST(strftime('%s', start_at) AS INTEGER) * 10000000 + 621355968000000000 + CASE WHEN instr(start_at, '.') = 0 THEN 0 ELSE CAST(substr(substr(start_at, instr(start_at, '.') + 1, length(start_at) - instr(start_at, '.') - 6) || '0000000', 1, 7) AS INTEGER) END WHERE typeof(start_at) = 'text';");
            migrationBuilder.Sql("UPDATE time_offs SET end_at = CAST(strftime('%s', end_at) AS INTEGER) * 10000000 + 621355968000000000 + CASE WHEN instr(end_at, '.') = 0 THEN 0 ELSE CAST(substr(substr(end_at, instr(end_at, '.') + 1, length(end_at) - instr(end_at, '.') - 6) || '0000000', 1, 7) AS INTEGER) END WHERE typeof(end_at) = 'text';");
            migrationBuilder.Sql("UPDATE appointments SET start_at = CAST(strftime('%s', start_at) AS INTEGER) * 10000000 + 621355968000000000 + CASE WHEN instr(start_at, '.') = 0 THEN 0 ELSE CAST(substr(substr(start_at, instr(start_at, '.') + 1, length(start_at) - instr(start_at, '.') - 6) || '0000000', 1, 7) AS INTEGER) END WHERE typeof(start_at) = 'text';");
            migrationBuilder.Sql("UPDATE appointments SET end_at = CAST(strftime('%s', end_at) AS INTEGER) * 10000000 + 621355968000000000 + CASE WHEN instr(end_at, '.') = 0 THEN 0 ELSE CAST(substr(substr(end_at, instr(end_at, '.') + 1, length(end_at) - instr(end_at, '.') - 6) || '0000000', 1, 7) AS INTEGER) END WHERE typeof(end_at) = 'text';");
            migrationBuilder.Sql("UPDATE appointments SET reminder24h_sent_at = CAST(strftime('%s', reminder24h_sent_at) AS INTEGER) * 10000000 + 621355968000000000 + CASE WHEN instr(reminder24h_sent_at, '.') = 0 THEN 0 ELSE CAST(substr(substr(reminder24h_sent_at, instr(reminder24h_sent_at, '.') + 1, length(reminder24h_sent_at) - instr(reminder24h_sent_at, '.') - 6) || '0000000', 1, 7) AS INTEGER) END WHERE typeof(reminder24h_sent_at) = 'text';");
            migrationBuilder.Sql("UPDATE appointments SET reminder5h_sent_at = CAST(strftime('%s', reminder5h_sent_at) AS INTEGER) * 10000000 + 621355968000000000 + CASE WHEN instr(reminder5h_sent_at, '.') = 0 THEN 0 ELSE CAST(substr(substr(reminder5h_sent_at, instr(reminder5h_sent_at, '.') + 1, length(reminder5h_sent_at) - instr(reminder5h_sent_at, '.') - 6) || '0000000', 1, 7) AS INTEGER) END WHERE typeof(reminder5h_sent_at) = 'text';");
            migrationBuilder.Sql("UPDATE appointment_histories SET previous_start_at = CAST(strftime('%s', previous_start_at) AS INTEGER) * 10000000 + 621355968000000000 + CASE WHEN instr(previous_start_at, '.') = 0 THEN 0 ELSE CAST(substr(substr(previous_start_at, instr(previous_start_at, '.') + 1, length(previous_start_at) - instr(previous_start_at, '.') - 6) || '0000000', 1, 7) AS INTEGER) END WHERE typeof(previous_start_at) = 'text';");
            migrationBuilder.Sql("UPDATE appointment_histories SET previous_end_at = CAST(strftime('%s', previous_end_at) AS INTEGER) * 10000000 + 621355968000000000 + CASE WHEN instr(previous_end_at, '.') = 0 THEN 0 ELSE CAST(substr(substr(previous_end_at, instr(previous_end_at, '.') + 1, length(previous_end_at) - instr(previous_end_at, '.') - 6) || '0000000', 1, 7) AS INTEGER) END WHERE typeof(previous_end_at) = 'text';");
            migrationBuilder.Sql("UPDATE appointment_histories SET changed_at = CAST(strftime('%s', changed_at) AS INTEGER) * 10000000 + 621355968000000000 + CASE WHEN instr(changed_at, '.') = 0 THEN 0 ELSE CAST(substr(substr(changed_at, instr(changed_at, '.') + 1, length(changed_at) - instr(changed_at, '.') - 6) || '0000000', 1, 7) AS INTEGER) END WHERE typeof(changed_at) = 'text';");

            migrationBuilder.AlterColumn<long>(
                name: "start_at",
                table: "time_offs",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<long>(
                name: "end_at",
                table: "time_offs",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<long>(
                name: "start_at",
                table: "appointments",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<long>(
                name: "reminder5h_sent_at",
                table: "appointments",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "reminder24h_sent_at",
                table: "appointments",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(DateTimeOffset),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<long>(
                name: "end_at",
                table: "appointments",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<long>(
                name: "previous_start_at",
                table: "appointment_histories",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<long>(
                name: "previous_end_at",
                table: "appointment_histories",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<long>(
                name: "changed_at",
                table: "appointment_histories",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "TEXT");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "start_at",
                table: "time_offs",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "end_at",
                table: "time_offs",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "start_at",
                table: "appointments",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "reminder5h_sent_at",
                table: "appointments",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "reminder24h_sent_at",
                table: "appointments",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "end_at",
                table: "appointments",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "previous_start_at",
                table: "appointment_histories",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "previous_end_at",
                table: "appointment_histories",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "changed_at",
                table: "appointment_histories",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "INTEGER");
        }
    }
}
