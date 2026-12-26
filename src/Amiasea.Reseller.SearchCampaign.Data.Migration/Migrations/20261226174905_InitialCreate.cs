using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Amiasea.Reseller.SearchCampaign.Data.Migration.Migrations;

/// <inheritdoc />
public partial class _20261226174905_InitialCreate : Microsoft.EntityFrameworkCore.Migrations.Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "Campaign");

        migrationBuilder.CreateSequence(
            name: "ItemizedProductSequence",
            schema: "Campaign");

        migrationBuilder.CreateSequence(
            name: "ListingSequence",
            schema: "Campaign");

        migrationBuilder.CreateTable(
            name: "AnalysisInstructions",
            schema: "Campaign",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                PromptTemplate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ModelName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Version = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AnalysisInstructions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SearchCampaigns",
            schema: "Campaign",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                DiscoveryInstructions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                GlobalValuationPrompt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                MinimumTargetMargin = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SearchCampaigns", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SourceProviders",
            schema: "Campaign",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Type = table.Column<int>(type: "int", nullable: false),
                WebsiteUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                IsEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SourceProviders", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SearchTargets",
            schema: "Campaign",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SearchCampaignId = table.Column<int>(type: "int", nullable: false),
                FuzzyQuery = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                IsPartOrComponent = table.Column<bool>(type: "bit", nullable: false),
                EstimatedResaleValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SearchTargets", x => x.Id);
                table.ForeignKey(
                    name: "FK_SearchTargets_SearchCampaigns_SearchCampaignId",
                    column: x => x.SearchCampaignId,
                    principalSchema: "Campaign",
                    principalTable: "SearchCampaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SourceConfigs",
            schema: "Campaign",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SourceProviderId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Endpoint = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                ConfigurationJson = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                IsEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SourceConfigs", x => x.Id);
                table.ForeignKey(
                    name: "FK_SourceConfigs_SourceProviders_SourceProviderId",
                    column: x => x.SourceProviderId,
                    principalSchema: "Campaign",
                    principalTable: "SourceProviders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CampaignSourceAssignments",
            schema: "Campaign",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SearchCampaignId = table.Column<int>(type: "int", nullable: false),
                SourceConfigId = table.Column<int>(type: "int", nullable: false),
                IsEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                AssignmentInstructions = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CampaignSourceAssignments", x => x.Id);
                table.ForeignKey(
                    name: "FK_CampaignSourceAssignments_SearchCampaigns_SearchCampaignId",
                    column: x => x.SearchCampaignId,
                    principalSchema: "Campaign",
                    principalTable: "SearchCampaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CampaignSourceAssignments_SourceConfigs_SourceConfigId",
                    column: x => x.SourceConfigId,
                    principalSchema: "Campaign",
                    principalTable: "SourceConfigs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Quotas",
            schema: "Campaign",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SearchCampaignId = table.Column<int>(type: "int", nullable: false),
                SourceConfigId = table.Column<int>(type: "int", nullable: true),
                Metric = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                Window = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                MaximumUnits = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Quotas", x => x.Id);
                table.CheckConstraint("CK_CampaignQuota_MaximumUnits", "[MaximumUnits] > 0");
                table.ForeignKey(
                    name: "FK_Quotas_SearchCampaigns_SearchCampaignId",
                    column: x => x.SearchCampaignId,
                    principalSchema: "Campaign",
                    principalTable: "SearchCampaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Quotas_SourceConfigs_SourceConfigId",
                    column: x => x.SourceConfigId,
                    principalSchema: "Campaign",
                    principalTable: "SourceConfigs",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "QuotaUsages",
            schema: "Campaign",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CampaignQuotaId = table.Column<int>(type: "int", nullable: false),
                WindowStartsAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UnitsConsumed = table.Column<int>(type: "int", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_QuotaUsages", x => x.Id);
                table.CheckConstraint("CK_CampaignQuotaUsage_UnitsConsumed", "[UnitsConsumed] >= 0");
                table.ForeignKey(
                    name: "FK_QuotaUsages_Quotas_CampaignQuotaId",
                    column: x => x.CampaignQuotaId,
                    principalSchema: "Campaign",
                    principalTable: "Quotas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AnalysisRuns",
            schema: "Campaign",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ListingItemizationEventId = table.Column<int>(type: "int", nullable: false),
                ListingValuationEventId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AnalysisRuns", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ItemizedProducts",
            schema: "Campaign",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [Campaign].[ItemizedProductSequence]"),
                PartNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Condition = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ListingItemizationEventId = table.Column<int>(type: "int", nullable: false),
                ListingId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ItemizedProducts", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ListingAnalysisEvents",
            schema: "Campaign",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OccurredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                EvidenceJson = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                AnalysisInstructionId = table.Column<int>(type: "int", nullable: true),
                ListingId = table.Column<int>(type: "int", nullable: false),
                AnalysisRunId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ListingAnalysisEvents", x => x.Id);
                table.ForeignKey(
                    name: "FK_ListingAnalysisEvents_AnalysisInstructions_AnalysisInstructionId",
                    column: x => x.AnalysisInstructionId,
                    principalSchema: "Campaign",
                    principalTable: "AnalysisInstructions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_ListingAnalysisEvents_AnalysisRuns_AnalysisRunId",
                    column: x => x.AnalysisRunId,
                    principalSchema: "Campaign",
                    principalTable: "AnalysisRuns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ListingItemizationEvents",
            schema: "Campaign",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ListingItemizationEvents", x => x.Id);
                table.ForeignKey(
                    name: "FK_ListingItemizationEvents_ListingAnalysisEvents_Id",
                    column: x => x.Id,
                    principalSchema: "Campaign",
                    principalTable: "ListingAnalysisEvents",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ListingMedia",
            schema: "Campaign",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ListingId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ListingMedia", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Listings",
            schema: "Campaign",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [Campaign].[ListingSequence]"),
                SearchCampaignId = table.Column<int>(type: "int", nullable: false),
                SourceConfigId = table.Column<int>(type: "int", nullable: true),
                ListingUrl = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                ExternalListingId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                RawTitle = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                RawDescription = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false, defaultValue: "USD"),
                AskingPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                PostedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                EndsAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                ListingStatusWorkflowId = table.Column<int>(type: "int", nullable: true),
                SellerName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                ContactEmail = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                ContactPhone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                DirectMessageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                TotalEstimatedResaleValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                DiscoveredAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Listings", x => x.Id);
                table.ForeignKey(
                    name: "FK_Listings_SearchCampaigns_SearchCampaignId",
                    column: x => x.SearchCampaignId,
                    principalSchema: "Campaign",
                    principalTable: "SearchCampaigns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Listings_SourceConfigs_SourceConfigId",
                    column: x => x.SourceConfigId,
                    principalSchema: "Campaign",
                    principalTable: "SourceConfigs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "ListingStatusWorkflows",
            schema: "Campaign",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ListingId = table.Column<int>(type: "int", nullable: false),
                ListingStatus = table.Column<int>(type: "int", nullable: false),
                AnalysisRunId = table.Column<int>(type: "int", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PeriodStart = table.Column<DateTime>(type: "datetime2", nullable: false),
                PeriodEnd = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ListingStatusWorkflows", x => x.Id);
                table.ForeignKey(
                    name: "FK_ListingStatusWorkflows_AnalysisRuns_AnalysisRunId",
                    column: x => x.AnalysisRunId,
                    principalSchema: "Campaign",
                    principalTable: "AnalysisRuns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ListingStatusWorkflows_Listings_ListingId",
                    column: x => x.ListingId,
                    principalSchema: "Campaign",
                    principalTable: "Listings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ListingValuationEvents",
            schema: "Campaign",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                ListingValuationId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ListingValuationEvents", x => x.Id);
                table.ForeignKey(
                    name: "FK_ListingValuationEvents_ListingAnalysisEvents_Id",
                    column: x => x.Id,
                    principalSchema: "Campaign",
                    principalTable: "ListingAnalysisEvents",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ListingValuations",
            schema: "Campaign",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ListingValuationEventId = table.Column<int>(type: "int", nullable: false),
                Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Justification = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ListingValuations", x => x.Id);
                table.ForeignKey(
                    name: "FK_ListingValuations_ListingValuationEvents_ListingValuationEventId",
                    column: x => x.ListingValuationEventId,
                    principalSchema: "Campaign",
                    principalTable: "ListingValuationEvents",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AnalysisRuns_ListingItemizationEventId",
            schema: "Campaign",
            table: "AnalysisRuns",
            column: "ListingItemizationEventId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AnalysisRuns_ListingValuationEventId",
            schema: "Campaign",
            table: "AnalysisRuns",
            column: "ListingValuationEventId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CampaignSourceAssignments_SearchCampaignId_SourceConfigId",
            schema: "Campaign",
            table: "CampaignSourceAssignments",
            columns: new[] { "SearchCampaignId", "SourceConfigId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CampaignSourceAssignments_SourceConfigId",
            schema: "Campaign",
            table: "CampaignSourceAssignments",
            column: "SourceConfigId");

        migrationBuilder.CreateIndex(
            name: "IX_ItemizedProducts_ListingId",
            schema: "Campaign",
            table: "ItemizedProducts",
            column: "ListingId");

        migrationBuilder.CreateIndex(
            name: "IX_ItemizedProducts_ListingItemizationEventId",
            schema: "Campaign",
            table: "ItemizedProducts",
            column: "ListingItemizationEventId");

        migrationBuilder.CreateIndex(
            name: "IX_ListingAnalysisEvents_AnalysisInstructionId",
            schema: "Campaign",
            table: "ListingAnalysisEvents",
            column: "AnalysisInstructionId");

        migrationBuilder.CreateIndex(
            name: "IX_ListingAnalysisEvents_AnalysisRunId",
            schema: "Campaign",
            table: "ListingAnalysisEvents",
            column: "AnalysisRunId");

        migrationBuilder.CreateIndex(
            name: "IX_ListingAnalysisEvents_ListingId",
            schema: "Campaign",
            table: "ListingAnalysisEvents",
            column: "ListingId");

        migrationBuilder.CreateIndex(
            name: "IX_ListingMedia_ListingId",
            schema: "Campaign",
            table: "ListingMedia",
            column: "ListingId");

        migrationBuilder.CreateIndex(
            name: "IX_Listings_ListingStatusWorkflowId",
            schema: "Campaign",
            table: "Listings",
            column: "ListingStatusWorkflowId",
            unique: true,
            filter: "[ListingStatusWorkflowId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Listings_SearchCampaignId",
            schema: "Campaign",
            table: "Listings",
            column: "SearchCampaignId");

        migrationBuilder.CreateIndex(
            name: "IX_Listings_SourceConfigId",
            schema: "Campaign",
            table: "Listings",
            column: "SourceConfigId");

        migrationBuilder.CreateIndex(
            name: "IX_ListingStatusWorkflows_AnalysisRunId",
            schema: "Campaign",
            table: "ListingStatusWorkflows",
            column: "AnalysisRunId");

        migrationBuilder.CreateIndex(
            name: "IX_ListingStatusWorkflows_ListingId",
            schema: "Campaign",
            table: "ListingStatusWorkflows",
            column: "ListingId");

        migrationBuilder.CreateIndex(
            name: "IX_ListingValuationEvents_ListingValuationId",
            schema: "Campaign",
            table: "ListingValuationEvents",
            column: "ListingValuationId",
            unique: true,
            filter: "[ListingValuationId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_ListingValuations_ListingValuationEventId",
            schema: "Campaign",
            table: "ListingValuations",
            column: "ListingValuationEventId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Quotas_SearchCampaignId_SourceConfigId_Metric_Window",
            schema: "Campaign",
            table: "Quotas",
            columns: new[] { "SearchCampaignId", "SourceConfigId", "Metric", "Window" },
            unique: true,
            filter: "[SourceConfigId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Quotas_SourceConfigId",
            schema: "Campaign",
            table: "Quotas",
            column: "SourceConfigId");

        migrationBuilder.CreateIndex(
            name: "IX_QuotaUsages_CampaignQuotaId_WindowStartsAt",
            schema: "Campaign",
            table: "QuotaUsages",
            columns: new[] { "CampaignQuotaId", "WindowStartsAt" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SearchTargets_SearchCampaignId",
            schema: "Campaign",
            table: "SearchTargets",
            column: "SearchCampaignId");

        migrationBuilder.CreateIndex(
            name: "IX_SourceConfigs_SourceProviderId",
            schema: "Campaign",
            table: "SourceConfigs",
            column: "SourceProviderId");

        migrationBuilder.CreateIndex(
            name: "IX_SourceProviders_Code",
            schema: "Campaign",
            table: "SourceProviders",
            column: "Code",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_AnalysisRuns_ListingItemizationEvents_ListingItemizationEventId",
            schema: "Campaign",
            table: "AnalysisRuns",
            column: "ListingItemizationEventId",
            principalSchema: "Campaign",
            principalTable: "ListingItemizationEvents",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_AnalysisRuns_ListingValuationEvents_ListingValuationEventId",
            schema: "Campaign",
            table: "AnalysisRuns",
            column: "ListingValuationEventId",
            principalSchema: "Campaign",
            principalTable: "ListingValuationEvents",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_ItemizedProducts_ListingItemizationEvents_ListingItemizationEventId",
            schema: "Campaign",
            table: "ItemizedProducts",
            column: "ListingItemizationEventId",
            principalSchema: "Campaign",
            principalTable: "ListingItemizationEvents",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_ItemizedProducts_Listings_ListingId",
            schema: "Campaign",
            table: "ItemizedProducts",
            column: "ListingId",
            principalSchema: "Campaign",
            principalTable: "Listings",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_ListingAnalysisEvents_Listings_ListingId",
            schema: "Campaign",
            table: "ListingAnalysisEvents",
            column: "ListingId",
            principalSchema: "Campaign",
            principalTable: "Listings",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_ListingMedia_Listings_ListingId",
            schema: "Campaign",
            table: "ListingMedia",
            column: "ListingId",
            principalSchema: "Campaign",
            principalTable: "Listings",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Listings_ListingStatusWorkflows_ListingStatusWorkflowId",
            schema: "Campaign",
            table: "Listings",
            column: "ListingStatusWorkflowId",
            principalSchema: "Campaign",
            principalTable: "ListingStatusWorkflows",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_ListingValuationEvents_ListingValuations_ListingValuationId",
            schema: "Campaign",
            table: "ListingValuationEvents",
            column: "ListingValuationId",
            principalSchema: "Campaign",
            principalTable: "ListingValuations",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_AnalysisRuns_ListingItemizationEvents_ListingItemizationEventId",
            schema: "Campaign",
            table: "AnalysisRuns");

        migrationBuilder.DropForeignKey(
            name: "FK_AnalysisRuns_ListingValuationEvents_ListingValuationEventId",
            schema: "Campaign",
            table: "AnalysisRuns");

        migrationBuilder.DropForeignKey(
            name: "FK_ListingValuations_ListingValuationEvents_ListingValuationEventId",
            schema: "Campaign",
            table: "ListingValuations");

        migrationBuilder.DropForeignKey(
            name: "FK_Listings_SearchCampaigns_SearchCampaignId",
            schema: "Campaign",
            table: "Listings");

        migrationBuilder.DropForeignKey(
            name: "FK_Listings_SourceConfigs_SourceConfigId",
            schema: "Campaign",
            table: "Listings");

        migrationBuilder.DropForeignKey(
            name: "FK_ListingStatusWorkflows_Listings_ListingId",
            schema: "Campaign",
            table: "ListingStatusWorkflows");

        migrationBuilder.DropTable(
            name: "CampaignSourceAssignments",
            schema: "Campaign");

        migrationBuilder.DropTable(
            name: "ItemizedProducts",
            schema: "Campaign");

        migrationBuilder.DropTable(
            name: "ListingMedia",
            schema: "Campaign");

        migrationBuilder.DropTable(
            name: "QuotaUsages",
            schema: "Campaign");

        migrationBuilder.DropTable(
            name: "SearchTargets",
            schema: "Campaign");

        migrationBuilder.DropTable(
            name: "Quotas",
            schema: "Campaign");

        migrationBuilder.DropTable(
            name: "ListingItemizationEvents",
            schema: "Campaign");

        migrationBuilder.DropTable(
            name: "ListingValuationEvents",
            schema: "Campaign");

        migrationBuilder.DropTable(
            name: "ListingAnalysisEvents",
            schema: "Campaign");

        migrationBuilder.DropTable(
            name: "ListingValuations",
            schema: "Campaign");

        migrationBuilder.DropTable(
            name: "AnalysisInstructions",
            schema: "Campaign");

        migrationBuilder.DropTable(
            name: "SearchCampaigns",
            schema: "Campaign");

        migrationBuilder.DropTable(
            name: "SourceConfigs",
            schema: "Campaign");

        migrationBuilder.DropTable(
            name: "SourceProviders",
            schema: "Campaign");

        migrationBuilder.DropTable(
            name: "Listings",
            schema: "Campaign");

        migrationBuilder.DropTable(
            name: "ListingStatusWorkflows",
            schema: "Campaign");

        migrationBuilder.DropTable(
            name: "AnalysisRuns",
            schema: "Campaign");

        migrationBuilder.DropSequence(
            name: "ItemizedProductSequence",
            schema: "Campaign");

        migrationBuilder.DropSequence(
            name: "ListingSequence",
            schema: "Campaign");
    }
}
