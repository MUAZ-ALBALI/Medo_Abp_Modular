using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Medo.TenantMigrations;

/// <inheritdoc />
public partial class _20261129132738_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AbpAuditLogExcelFiles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                FileName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpAuditLogExcelFiles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpAuditLogs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ApplicationName = table.Column<string>(type: "character varying(96)", maxLength: 96, nullable: true),
                UserId = table.Column<Guid>(type: "uuid", nullable: true),
                UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                TenantName = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                ImpersonatorUserId = table.Column<Guid>(type: "uuid", nullable: true),
                ImpersonatorUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                ImpersonatorTenantId = table.Column<Guid>(type: "uuid", nullable: true),
                ImpersonatorTenantName = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                ExecutionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                ExecutionDuration = table.Column<int>(type: "integer", nullable: false),
                ClientIpAddress = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                ClientName = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                ClientId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                CorrelationId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                BrowserInfo = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                HttpMethod = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                Url = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                Exceptions = table.Column<string>(type: "text", nullable: true),
                Comments = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                HttpStatusCode = table.Column<int>(type: "integer", nullable: true),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpAuditLogs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpBlobContainers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpBlobContainers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpLanguageTexts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                ResourceName = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                CultureName = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                Name = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                Value = table.Column<string>(type: "character varying(65536)", maxLength: 65536, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpLanguageTexts", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpOrganizationUnits",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                ParentId = table.Column<Guid>(type: "uuid", nullable: true),
                Code = table.Column<string>(type: "character varying(95)", maxLength: 95, nullable: false),
                DisplayName = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                EntityVersion = table.Column<int>(type: "integer", nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpOrganizationUnits", x => x.Id);
                table.ForeignKey(
                    name: "FK_AbpOrganizationUnits_AbpOrganizationUnits_ParentId",
                    column: x => x.ParentId,
                    principalTable: "AbpOrganizationUnits",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "AbpPermissionGrants",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                ProviderName = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                ProviderKey = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpPermissionGrants", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpResourcePermissionGrants",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                ProviderName = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                ProviderKey = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                ResourceName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                ResourceKey = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpResourcePermissionGrants", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpRoles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                IsDefault = table.Column<bool>(type: "boolean", nullable: false),
                IsStatic = table.Column<bool>(type: "boolean", nullable: false),
                IsPublic = table.Column<bool>(type: "boolean", nullable: false),
                EntityVersion = table.Column<int>(type: "integer", nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpRoles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpSecurityLogs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                ApplicationName = table.Column<string>(type: "character varying(96)", maxLength: 96, nullable: true),
                Identity = table.Column<string>(type: "character varying(96)", maxLength: 96, nullable: true),
                Action = table.Column<string>(type: "character varying(96)", maxLength: 96, nullable: true),
                UserId = table.Column<Guid>(type: "uuid", nullable: true),
                UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                TenantName = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                ClientId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                CorrelationId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                ClientIpAddress = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                BrowserInfo = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpSecurityLogs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpSessions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SessionId = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                Device = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                DeviceInfo = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                ClientId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                IpAddresses = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                SignedIn = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                LastAccessed = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                ExtraProperties = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpSessions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpTextTemplateContents",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                CultureName = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                Content = table.Column<string>(type: "character varying(65535)", maxLength: 65535, nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpTextTemplateContents", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpUserDelegations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                SourceUserId = table.Column<Guid>(type: "uuid", nullable: false),
                TargetUserId = table.Column<Guid>(type: "uuid", nullable: false),
                StartTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                EndTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpUserDelegations", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AbpUsers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                Surname = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                PasswordHash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                SecurityStamp = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                IsExternal = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                PhoneNumber = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                AccessFailedCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                ShouldChangePasswordOnNextLogin = table.Column<bool>(type: "boolean", nullable: false),
                EntityVersion = table.Column<int>(type: "integer", nullable: false),
                LastPasswordChangeTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LastSignInTime = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                Leaved = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AIManagementApplicationAIProviders",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ApplicationName = table.Column<string>(type: "text", nullable: false),
                SupportedProviders = table.Column<string>(type: "text", nullable: false),
                SupportedEmbedderProviders = table.Column<string>(type: "text", nullable: false),
                SupportedVectorStoreProviders = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AIManagementApplicationAIProviders", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AIManagementDocumentChunks",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                WorkspaceId = table.Column<Guid>(type: "uuid", nullable: false),
                DataSourceId = table.Column<Guid>(type: "uuid", nullable: false),
                Content = table.Column<string>(type: "text", nullable: false),
                ChunkIndex = table.Column<int>(type: "integer", nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AIManagementDocumentChunks", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AIManagementMcpServers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                DisplayName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                Description = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                TransportType = table.Column<int>(type: "integer", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                Command = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                Arguments = table.Column<string>(type: "character varying(4096)", maxLength: 4096, nullable: true),
                WorkingDirectory = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                EnvironmentVariables = table.Column<string>(type: "character varying(8192)", maxLength: 8192, nullable: true),
                Endpoint = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                Headers = table.Column<string>(type: "character varying(8192)", maxLength: 8192, nullable: true),
                AuthType = table.Column<int>(type: "integer", nullable: false),
                ApiKey = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                CustomAuthHeaderName = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                CustomAuthHeaderValue = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AIManagementMcpServers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AIManagementWorkspaceDataSources",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                WorkspaceId = table.Column<Guid>(type: "uuid", nullable: false),
                SourceType = table.Column<int>(type: "integer", nullable: false),
                SourceUrl = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                SourceTitle = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                FetchedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                FileName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                BlobName = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                ContentType = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                FileSize = table.Column<long>(type: "bigint", nullable: false),
                IsProcessed = table.Column<bool>(type: "boolean", nullable: false),
                ProcessedTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                Description = table.Column<string>(type: "text", nullable: true),
                LastError = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                LastErrorTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                IndexingRunId = table.Column<Guid>(type: "uuid", nullable: true),
                IndexingTotalChunkCount = table.Column<int>(type: "integer", nullable: true),
                IndexingCompletedChunkCount = table.Column<int>(type: "integer", nullable: true),
                IndexingStartedTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                IndexingLastProgressTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AIManagementWorkspaceDataSources", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AIManagementWorkspaces",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ApplicationName = table.Column<string>(type: "text", nullable: true),
                Name = table.Column<string>(type: "text", nullable: false),
                Provider = table.Column<string>(type: "text", nullable: true),
                ApiKey = table.Column<string>(type: "text", nullable: true),
                ModelName = table.Column<string>(type: "text", nullable: true),
                SystemPrompt = table.Column<string>(type: "text", nullable: true),
                Temperature = table.Column<float>(type: "real", nullable: true),
                ApiBaseUrl = table.Column<string>(type: "text", nullable: true),
                Description = table.Column<string>(type: "text", nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                OverrideSystemConfiguration = table.Column<bool>(type: "boolean", nullable: false),
                IsSystem = table.Column<bool>(type: "boolean", nullable: false),
                RequiredPermissionName = table.Column<string>(type: "text", nullable: true),
                EmbedderProvider = table.Column<string>(type: "text", nullable: true),
                EmbedderModelName = table.Column<string>(type: "text", nullable: true),
                EmbedderApiKey = table.Column<string>(type: "text", nullable: true),
                EmbedderApiBaseUrl = table.Column<string>(type: "text", nullable: true),
                VectorStoreProvider = table.Column<string>(type: "text", nullable: true),
                VectorStoreSettings = table.Column<string>(type: "text", nullable: true),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AIManagementWorkspaces", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AppAuthors",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                BirthDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                ShortBio = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppAuthors", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ChatConversations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                TargetUserId = table.Column<Guid>(type: "uuid", nullable: false),
                LastMessageSide = table.Column<byte>(type: "smallint", nullable: false),
                LastMessage = table.Column<string>(type: "character varying(4096)", maxLength: 4096, nullable: true),
                LastMessageDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                UnreadMessageCount = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ChatConversations", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ChatMessages",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                Text = table.Column<string>(type: "character varying(4096)", maxLength: 4096, nullable: false),
                IsAllRead = table.Column<bool>(type: "boolean", nullable: false),
                ReadTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ChatMessages", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ChatUsers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                Surname = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                PhoneNumber = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ChatUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsBlogFeatures",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                BlogId = table.Column<Guid>(type: "uuid", nullable: false),
                FeatureName = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                IsEnabled = table.Column<bool>(type: "boolean", nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsBlogFeatures", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsBlogs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Slug = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsBlogs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsComments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                EntityType = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                EntityId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Text = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                RepliedCommentId = table.Column<Guid>(type: "uuid", nullable: true),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                Url = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                IdempotencyToken = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                IsApproved = table.Column<bool>(type: "boolean", nullable: true),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsComments", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsEntityTags",
            columns: table => new
            {
                TagId = table.Column<Guid>(type: "uuid", nullable: false),
                EntityId = table.Column<string>(type: "text", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsEntityTags", x => new { x.EntityId, x.TagId });
            });

        migrationBuilder.CreateTable(
            name: "CmsFaqGroups",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsFaqGroups", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsFaqQuestions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                SectionId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Text = table.Column<string>(type: "character varying(16384)", maxLength: 16384, nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsFaqQuestions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsFaqSections",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                GroupId = table.Column<Guid>(type: "uuid", nullable: false),
                GroupName = table.Column<string>(type: "text", nullable: true),
                Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Order = table.Column<int>(type: "integer", nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsFaqSections", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsGlobalResources",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                Value = table.Column<string>(type: "text", maxLength: 2147483647, nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsGlobalResources", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsMediaDescriptors",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                EntityType = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                MimeType = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                Size = table.Column<long>(type: "bigint", maxLength: 2147483647, nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsMediaDescriptors", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsMenuItems",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ParentId = table.Column<Guid>(type: "uuid", nullable: true),
                DisplayName = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                Url = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                Icon = table.Column<string>(type: "text", nullable: true),
                Order = table.Column<int>(type: "integer", nullable: false),
                Target = table.Column<string>(type: "text", nullable: true),
                ElementId = table.Column<string>(type: "text", nullable: true),
                CssClass = table.Column<string>(type: "text", nullable: true),
                PageId = table.Column<Guid>(type: "uuid", nullable: true),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                RequiredPermissionName = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsMenuItems", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsNewsletterRecords",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                EmailAddress = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                IsEmailConfirmed = table.Column<bool>(type: "boolean", nullable: true),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsNewsletterRecords", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsPageFeedbacks",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                EntityType = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                EntityId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                Url = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                IsUseful = table.Column<bool>(type: "boolean", nullable: false),
                UserNote = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                AdminNote = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                IsHandled = table.Column<bool>(type: "boolean", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                FeedbackUserId = table.Column<Guid>(type: "uuid", nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsPageFeedbacks", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsPageFeedbackSettings",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                EntityType = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                EmailAddresses = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsPageFeedbackSettings", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsPages",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                Title = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Slug = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Content = table.Column<string>(type: "text", maxLength: 2147483647, nullable: true),
                Script = table.Column<string>(type: "text", nullable: true),
                Style = table.Column<string>(type: "text", nullable: true),
                IsHomePage = table.Column<bool>(type: "boolean", nullable: false),
                EntityVersion = table.Column<int>(type: "integer", nullable: false),
                LayoutName = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<int>(type: "integer", nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsPages", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsPolls",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Question = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                Code = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                Widget = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                AllowMultipleVote = table.Column<bool>(type: "boolean", nullable: false),
                VoteCount = table.Column<int>(type: "integer", nullable: false),
                ShowVoteCount = table.Column<bool>(type: "boolean", nullable: false),
                ShowResultWithoutGivingVote = table.Column<bool>(type: "boolean", nullable: false),
                ShowHoursLeft = table.Column<bool>(type: "boolean", nullable: false),
                StartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                EndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                ResultShowingEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsPolls", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsPollUserVotes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                PollId = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                PollOptionId = table.Column<Guid>(type: "uuid", nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsPollUserVotes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsRatings",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                EntityType = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                EntityId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                StarCount = table.Column<short>(type: "smallint", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsRatings", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsShortenedUrls",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Source = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                Target = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                IsRegex = table.Column<bool>(type: "boolean", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsShortenedUrls", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsTags",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                EntityType = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Name = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsTags", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsUserMarkedItems",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                EntityId = table.Column<string>(type: "text", nullable: false),
                EntityType = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsUserMarkedItems", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsUserReactions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                EntityType = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                EntityId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                ReactionName = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsUserReactions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CmsUsers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                Surname = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                PhoneNumber = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "FmDirectoryDescriptors",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                ParentId = table.Column<Guid>(type: "uuid", nullable: true),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FmDirectoryDescriptors", x => x.Id);
                table.ForeignKey(
                    name: "FK_FmDirectoryDescriptors_FmDirectoryDescriptors_ParentId",
                    column: x => x.ParentId,
                    principalTable: "FmDirectoryDescriptors",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "AbpAuditLogActions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                AuditLogId = table.Column<Guid>(type: "uuid", nullable: false),
                ServiceName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                MethodName = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                Parameters = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                ExecutionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                ExecutionDuration = table.Column<int>(type: "integer", nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpAuditLogActions", x => x.Id);
                table.ForeignKey(
                    name: "FK_AbpAuditLogActions_AbpAuditLogs_AuditLogId",
                    column: x => x.AuditLogId,
                    principalTable: "AbpAuditLogs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpEntityChanges",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AuditLogId = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                ChangeTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                ChangeType = table.Column<byte>(type: "smallint", nullable: false),
                EntityTenantId = table.Column<Guid>(type: "uuid", nullable: true),
                EntityId = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                EntityTypeFullName = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpEntityChanges", x => x.Id);
                table.ForeignKey(
                    name: "FK_AbpEntityChanges_AbpAuditLogs_AuditLogId",
                    column: x => x.AuditLogId,
                    principalTable: "AbpAuditLogs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpBlobs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ContainerId = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                Content = table.Column<byte[]>(type: "bytea", maxLength: 2147483647, nullable: true),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpBlobs", x => x.Id);
                table.ForeignKey(
                    name: "FK_AbpBlobs_AbpBlobContainers_ContainerId",
                    column: x => x.ContainerId,
                    principalTable: "AbpBlobContainers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpOrganizationUnitRoles",
            columns: table => new
            {
                RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                OrganizationUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpOrganizationUnitRoles", x => new { x.OrganizationUnitId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AbpOrganizationUnitRoles_AbpOrganizationUnits_OrganizationU~",
                    column: x => x.OrganizationUnitId,
                    principalTable: "AbpOrganizationUnits",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AbpOrganizationUnitRoles_AbpRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AbpRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpRoleClaims",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                ClaimType = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                ClaimValue = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpRoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AbpRoleClaims_AbpRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AbpRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpUserClaims",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                ClaimType = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                ClaimValue = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpUserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AbpUserClaims_AbpUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AbpUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpUserLogins",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                LoginProvider = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                ProviderKey = table.Column<string>(type: "character varying(196)", maxLength: 196, nullable: false),
                ProviderDisplayName = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpUserLogins", x => new { x.UserId, x.LoginProvider });
                table.ForeignKey(
                    name: "FK_AbpUserLogins_AbpUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AbpUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpUserOrganizationUnits",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                OrganizationUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpUserOrganizationUnits", x => new { x.OrganizationUnitId, x.UserId });
                table.ForeignKey(
                    name: "FK_AbpUserOrganizationUnits_AbpOrganizationUnits_OrganizationU~",
                    column: x => x.OrganizationUnitId,
                    principalTable: "AbpOrganizationUnits",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AbpUserOrganizationUnits_AbpUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AbpUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpUserPasskeys",
            columns: table => new
            {
                CredentialId = table.Column<byte[]>(type: "bytea", maxLength: 1024, nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                Data = table.Column<string>(type: "jsonb", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpUserPasskeys", x => x.CredentialId);
                table.ForeignKey(
                    name: "FK_AbpUserPasskeys_AbpUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AbpUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpUserPasswordHistories",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                Password = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpUserPasswordHistories", x => new { x.UserId, x.Password });
                table.ForeignKey(
                    name: "FK_AbpUserPasswordHistories_AbpUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AbpUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpUserRoles",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpUserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AbpUserRoles_AbpRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AbpRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AbpUserRoles_AbpUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AbpUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AbpUserTokens",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                LoginProvider = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                Value = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_AbpUserTokens_AbpUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AbpUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AIManagementWorkspaceMcpServers",
            columns: table => new
            {
                WorkspaceId = table.Column<Guid>(type: "uuid", nullable: false),
                McpServerId = table.Column<Guid>(type: "uuid", nullable: false),
                IsEnabled = table.Column<bool>(type: "boolean", nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AIManagementWorkspaceMcpServers", x => new { x.WorkspaceId, x.McpServerId });
                table.ForeignKey(
                    name: "FK_AIManagementWorkspaceMcpServers_AIManagementWorkspaces_Work~",
                    column: x => x.WorkspaceId,
                    principalTable: "AIManagementWorkspaces",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AppBooks",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                Type = table.Column<int>(type: "integer", nullable: false),
                PublishDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                Price = table.Column<float>(type: "real", nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AppBooks", x => x.Id);
                table.ForeignKey(
                    name: "FK_AppBooks_AppAuthors_AuthorId",
                    column: x => x.AuthorId,
                    principalTable: "AppAuthors",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ChatUserMessages",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                ChatMessageId = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                TargetUserId = table.Column<Guid>(type: "uuid", nullable: true),
                Side = table.Column<byte>(type: "smallint", nullable: false),
                IsRead = table.Column<bool>(type: "boolean", nullable: false),
                ReadTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ChatUserMessages", x => x.Id);
                table.ForeignKey(
                    name: "FK_ChatUserMessages_ChatMessages_ChatMessageId",
                    column: x => x.ChatMessageId,
                    principalTable: "ChatMessages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CmsNewsletterPreferences",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                NewsletterRecordId = table.Column<Guid>(type: "uuid", nullable: false),
                Preference = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                Source = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                SourceUrl = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsNewsletterPreferences", x => x.Id);
                table.ForeignKey(
                    name: "FK_CmsNewsletterPreferences_CmsNewsletterRecords_NewsletterRec~",
                    column: x => x.NewsletterRecordId,
                    principalTable: "CmsNewsletterRecords",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CmsPollOptions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                PollId = table.Column<Guid>(type: "uuid", nullable: false),
                Text = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                VoteCount = table.Column<int>(type: "integer", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                Order = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsPollOptions", x => x.Id);
                table.ForeignKey(
                    name: "FK_CmsPollOptions_CmsPolls_PollId",
                    column: x => x.PollId,
                    principalTable: "CmsPolls",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CmsBlogPosts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                BlogId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                Slug = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                ShortDescription = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                Content = table.Column<string>(type: "text", maxLength: 2147483647, nullable: true),
                CoverImageMediaId = table.Column<Guid>(type: "uuid", nullable: true),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false),
                EntityVersion = table.Column<int>(type: "integer", nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                DeleterId = table.Column<Guid>(type: "uuid", nullable: true),
                DeletionTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CmsBlogPosts", x => x.Id);
                table.ForeignKey(
                    name: "FK_CmsBlogPosts_CmsUsers_AuthorId",
                    column: x => x.AuthorId,
                    principalTable: "CmsUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "FmFileDescriptors",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                DirectoryId = table.Column<Guid>(type: "uuid", nullable: true),
                Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                MimeType = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                Size = table.Column<long>(type: "bigint", nullable: false),
                Shared = table.Column<bool>(type: "boolean", nullable: false),
                ExtraProperties = table.Column<string>(type: "text", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                CreationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                CreatorId = table.Column<Guid>(type: "uuid", nullable: true),
                LastModificationTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                LastModifierId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FmFileDescriptors", x => x.Id);
                table.ForeignKey(
                    name: "FK_FmFileDescriptors_FmDirectoryDescriptors_DirectoryId",
                    column: x => x.DirectoryId,
                    principalTable: "FmDirectoryDescriptors",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "AbpEntityPropertyChanges",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                EntityChangeId = table.Column<Guid>(type: "uuid", nullable: false),
                NewValue = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                OriginalValue = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                PropertyName = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                PropertyTypeFullName = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AbpEntityPropertyChanges", x => x.Id);
                table.ForeignKey(
                    name: "FK_AbpEntityPropertyChanges_AbpEntityChanges_EntityChangeId",
                    column: x => x.EntityChangeId,
                    principalTable: "AbpEntityChanges",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AbpAuditLogActions_AuditLogId",
            table: "AbpAuditLogActions",
            column: "AuditLogId");

        migrationBuilder.CreateIndex(
            name: "IX_AbpAuditLogActions_TenantId_ServiceName_MethodName_Executio~",
            table: "AbpAuditLogActions",
            columns: new[] { "TenantId", "ServiceName", "MethodName", "ExecutionTime" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpAuditLogs_TenantId_ExecutionTime",
            table: "AbpAuditLogs",
            columns: new[] { "TenantId", "ExecutionTime" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpAuditLogs_TenantId_UserId_ExecutionTime",
            table: "AbpAuditLogs",
            columns: new[] { "TenantId", "UserId", "ExecutionTime" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpBlobContainers_TenantId_Name",
            table: "AbpBlobContainers",
            columns: new[] { "TenantId", "Name" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpBlobs_ContainerId",
            table: "AbpBlobs",
            column: "ContainerId");

        migrationBuilder.CreateIndex(
            name: "IX_AbpBlobs_TenantId_ContainerId_Name",
            table: "AbpBlobs",
            columns: new[] { "TenantId", "ContainerId", "Name" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpEntityChanges_AuditLogId",
            table: "AbpEntityChanges",
            column: "AuditLogId");

        migrationBuilder.CreateIndex(
            name: "IX_AbpEntityChanges_TenantId_EntityTypeFullName_EntityId",
            table: "AbpEntityChanges",
            columns: new[] { "TenantId", "EntityTypeFullName", "EntityId" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpEntityPropertyChanges_EntityChangeId",
            table: "AbpEntityPropertyChanges",
            column: "EntityChangeId");

        migrationBuilder.CreateIndex(
            name: "IX_AbpLanguageTexts_TenantId_ResourceName_CultureName",
            table: "AbpLanguageTexts",
            columns: new[] { "TenantId", "ResourceName", "CultureName" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpOrganizationUnitRoles_RoleId_OrganizationUnitId",
            table: "AbpOrganizationUnitRoles",
            columns: new[] { "RoleId", "OrganizationUnitId" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpOrganizationUnits_Code",
            table: "AbpOrganizationUnits",
            column: "Code");

        migrationBuilder.CreateIndex(
            name: "IX_AbpOrganizationUnits_ParentId",
            table: "AbpOrganizationUnits",
            column: "ParentId");

        migrationBuilder.CreateIndex(
            name: "IX_AbpPermissionGrants_TenantId_Name_ProviderName_ProviderKey",
            table: "AbpPermissionGrants",
            columns: new[] { "TenantId", "Name", "ProviderName", "ProviderKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AbpResourcePermissionGrants_TenantId_Name_ResourceName_Reso~",
            table: "AbpResourcePermissionGrants",
            columns: new[] { "TenantId", "Name", "ResourceName", "ResourceKey", "ProviderName", "ProviderKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AbpRoleClaims_RoleId",
            table: "AbpRoleClaims",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "IX_AbpRoles_NormalizedName",
            table: "AbpRoles",
            column: "NormalizedName");

        migrationBuilder.CreateIndex(
            name: "IX_AbpSecurityLogs_TenantId_Action",
            table: "AbpSecurityLogs",
            columns: new[] { "TenantId", "Action" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpSecurityLogs_TenantId_ApplicationName",
            table: "AbpSecurityLogs",
            columns: new[] { "TenantId", "ApplicationName" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpSecurityLogs_TenantId_Identity",
            table: "AbpSecurityLogs",
            columns: new[] { "TenantId", "Identity" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpSecurityLogs_TenantId_UserId",
            table: "AbpSecurityLogs",
            columns: new[] { "TenantId", "UserId" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpSessions_Device",
            table: "AbpSessions",
            column: "Device");

        migrationBuilder.CreateIndex(
            name: "IX_AbpSessions_SessionId",
            table: "AbpSessions",
            column: "SessionId");

        migrationBuilder.CreateIndex(
            name: "IX_AbpSessions_TenantId_UserId",
            table: "AbpSessions",
            columns: new[] { "TenantId", "UserId" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpUserClaims_UserId",
            table: "AbpUserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AbpUserLogins_LoginProvider_ProviderKey",
            table: "AbpUserLogins",
            columns: new[] { "LoginProvider", "ProviderKey" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpUserOrganizationUnits_UserId_OrganizationUnitId",
            table: "AbpUserOrganizationUnits",
            columns: new[] { "UserId", "OrganizationUnitId" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpUserPasskeys_UserId",
            table: "AbpUserPasskeys",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AbpUserRoles_RoleId_UserId",
            table: "AbpUserRoles",
            columns: new[] { "RoleId", "UserId" });

        migrationBuilder.CreateIndex(
            name: "IX_AbpUsers_Email",
            table: "AbpUsers",
            column: "Email");

        migrationBuilder.CreateIndex(
            name: "IX_AbpUsers_NormalizedEmail",
            table: "AbpUsers",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "IX_AbpUsers_NormalizedUserName",
            table: "AbpUsers",
            column: "NormalizedUserName");

        migrationBuilder.CreateIndex(
            name: "IX_AbpUsers_UserName",
            table: "AbpUsers",
            column: "UserName");

        migrationBuilder.CreateIndex(
            name: "IX_AIManagementDocumentChunks_DataSourceId",
            table: "AIManagementDocumentChunks",
            column: "DataSourceId");

        migrationBuilder.CreateIndex(
            name: "IX_AIManagementDocumentChunks_WorkspaceId",
            table: "AIManagementDocumentChunks",
            column: "WorkspaceId");

        migrationBuilder.CreateIndex(
            name: "IX_AIManagementMcpServers_Name",
            table: "AIManagementMcpServers",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AIManagementWorkspaceDataSources_IndexingRunId",
            table: "AIManagementWorkspaceDataSources",
            column: "IndexingRunId");

        migrationBuilder.CreateIndex(
            name: "IX_AIManagementWorkspaceDataSources_IsProcessed",
            table: "AIManagementWorkspaceDataSources",
            column: "IsProcessed");

        migrationBuilder.CreateIndex(
            name: "IX_AIManagementWorkspaceDataSources_SourceType",
            table: "AIManagementWorkspaceDataSources",
            column: "SourceType");

        migrationBuilder.CreateIndex(
            name: "IX_AIManagementWorkspaceDataSources_WorkspaceId",
            table: "AIManagementWorkspaceDataSources",
            column: "WorkspaceId");

        migrationBuilder.CreateIndex(
            name: "IX_AIManagementWorkspaceMcpServers_McpServerId",
            table: "AIManagementWorkspaceMcpServers",
            column: "McpServerId");

        migrationBuilder.CreateIndex(
            name: "IX_AIManagementWorkspaceMcpServers_WorkspaceId",
            table: "AIManagementWorkspaceMcpServers",
            column: "WorkspaceId");

        migrationBuilder.CreateIndex(
            name: "IX_AIManagementWorkspaces_Name",
            table: "AIManagementWorkspaces",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AppBooks_AuthorId",
            table: "AppBooks",
            column: "AuthorId");

        migrationBuilder.CreateIndex(
            name: "IX_ChatConversations_UserId",
            table: "ChatConversations",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_ChatUserMessages_ChatMessageId",
            table: "ChatUserMessages",
            column: "ChatMessageId");

        migrationBuilder.CreateIndex(
            name: "IX_ChatUserMessages_UserId",
            table: "ChatUserMessages",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_ChatUserMessages_UserId_TargetUserId",
            table: "ChatUserMessages",
            columns: new[] { "UserId", "TargetUserId" });

        migrationBuilder.CreateIndex(
            name: "IX_CmsBlogPosts_AuthorId",
            table: "CmsBlogPosts",
            column: "AuthorId");

        migrationBuilder.CreateIndex(
            name: "IX_CmsBlogPosts_Slug_BlogId",
            table: "CmsBlogPosts",
            columns: new[] { "Slug", "BlogId" });

        migrationBuilder.CreateIndex(
            name: "IX_CmsComments_TenantId_EntityType_EntityId",
            table: "CmsComments",
            columns: new[] { "TenantId", "EntityType", "EntityId" });

        migrationBuilder.CreateIndex(
            name: "IX_CmsComments_TenantId_RepliedCommentId",
            table: "CmsComments",
            columns: new[] { "TenantId", "RepliedCommentId" });

        migrationBuilder.CreateIndex(
            name: "IX_CmsEntityTags_TenantId_EntityId_TagId",
            table: "CmsEntityTags",
            columns: new[] { "TenantId", "EntityId", "TagId" });

        migrationBuilder.CreateIndex(
            name: "IX_CmsFaqGroups_Name",
            table: "CmsFaqGroups",
            column: "Name");

        migrationBuilder.CreateIndex(
            name: "IX_CmsNewsletterPreferences_NewsletterRecordId",
            table: "CmsNewsletterPreferences",
            column: "NewsletterRecordId");

        migrationBuilder.CreateIndex(
            name: "IX_CmsNewsletterPreferences_TenantId_Preference_Source",
            table: "CmsNewsletterPreferences",
            columns: new[] { "TenantId", "Preference", "Source" });

        migrationBuilder.CreateIndex(
            name: "IX_CmsNewsletterRecords_TenantId_EmailAddress",
            table: "CmsNewsletterRecords",
            columns: new[] { "TenantId", "EmailAddress" });

        migrationBuilder.CreateIndex(
            name: "IX_CmsPageFeedbackSettings_TenantId_EntityType",
            table: "CmsPageFeedbackSettings",
            columns: new[] { "TenantId", "EntityType" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CmsPages_TenantId_Slug",
            table: "CmsPages",
            columns: new[] { "TenantId", "Slug" });

        migrationBuilder.CreateIndex(
            name: "IX_CmsPollOptions_PollId",
            table: "CmsPollOptions",
            column: "PollId");

        migrationBuilder.CreateIndex(
            name: "IX_CmsRatings_TenantId_EntityType_EntityId_CreatorId",
            table: "CmsRatings",
            columns: new[] { "TenantId", "EntityType", "EntityId", "CreatorId" });

        migrationBuilder.CreateIndex(
            name: "IX_CmsShortenedUrls_TenantId_Source",
            table: "CmsShortenedUrls",
            columns: new[] { "TenantId", "Source" });

        migrationBuilder.CreateIndex(
            name: "IX_CmsTags_TenantId_Name",
            table: "CmsTags",
            columns: new[] { "TenantId", "Name" });

        migrationBuilder.CreateIndex(
            name: "IX_CmsUserMarkedItems_TenantId_CreatorId_EntityType_EntityId",
            table: "CmsUserMarkedItems",
            columns: new[] { "TenantId", "CreatorId", "EntityType", "EntityId" });

        migrationBuilder.CreateIndex(
            name: "IX_CmsUserMarkedItems_TenantId_EntityType_EntityId",
            table: "CmsUserMarkedItems",
            columns: new[] { "TenantId", "EntityType", "EntityId" });

        migrationBuilder.CreateIndex(
            name: "IX_CmsUserReactions_TenantId_CreatorId_EntityType_EntityId_Rea~",
            table: "CmsUserReactions",
            columns: new[] { "TenantId", "CreatorId", "EntityType", "EntityId", "ReactionName" });

        migrationBuilder.CreateIndex(
            name: "IX_CmsUserReactions_TenantId_EntityType_EntityId_ReactionName",
            table: "CmsUserReactions",
            columns: new[] { "TenantId", "EntityType", "EntityId", "ReactionName" });

        migrationBuilder.CreateIndex(
            name: "IX_CmsUsers_TenantId_Email",
            table: "CmsUsers",
            columns: new[] { "TenantId", "Email" });

        migrationBuilder.CreateIndex(
            name: "IX_CmsUsers_TenantId_UserName",
            table: "CmsUsers",
            columns: new[] { "TenantId", "UserName" });

        migrationBuilder.CreateIndex(
            name: "IX_FmDirectoryDescriptors_ParentId",
            table: "FmDirectoryDescriptors",
            column: "ParentId");

        migrationBuilder.CreateIndex(
            name: "IX_FmDirectoryDescriptors_TenantId_ParentId_Name",
            table: "FmDirectoryDescriptors",
            columns: new[] { "TenantId", "ParentId", "Name" });

        migrationBuilder.CreateIndex(
            name: "IX_FmFileDescriptors_DirectoryId",
            table: "FmFileDescriptors",
            column: "DirectoryId");

        migrationBuilder.CreateIndex(
            name: "IX_FmFileDescriptors_TenantId_DirectoryId_Name",
            table: "FmFileDescriptors",
            columns: new[] { "TenantId", "DirectoryId", "Name" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AbpAuditLogActions");

        migrationBuilder.DropTable(
            name: "AbpAuditLogExcelFiles");

        migrationBuilder.DropTable(
            name: "AbpBlobs");

        migrationBuilder.DropTable(
            name: "AbpEntityPropertyChanges");

        migrationBuilder.DropTable(
            name: "AbpLanguageTexts");

        migrationBuilder.DropTable(
            name: "AbpOrganizationUnitRoles");

        migrationBuilder.DropTable(
            name: "AbpPermissionGrants");

        migrationBuilder.DropTable(
            name: "AbpResourcePermissionGrants");

        migrationBuilder.DropTable(
            name: "AbpRoleClaims");

        migrationBuilder.DropTable(
            name: "AbpSecurityLogs");

        migrationBuilder.DropTable(
            name: "AbpSessions");

        migrationBuilder.DropTable(
            name: "AbpTextTemplateContents");

        migrationBuilder.DropTable(
            name: "AbpUserClaims");

        migrationBuilder.DropTable(
            name: "AbpUserDelegations");

        migrationBuilder.DropTable(
            name: "AbpUserLogins");

        migrationBuilder.DropTable(
            name: "AbpUserOrganizationUnits");

        migrationBuilder.DropTable(
            name: "AbpUserPasskeys");

        migrationBuilder.DropTable(
            name: "AbpUserPasswordHistories");

        migrationBuilder.DropTable(
            name: "AbpUserRoles");

        migrationBuilder.DropTable(
            name: "AbpUserTokens");

        migrationBuilder.DropTable(
            name: "AIManagementApplicationAIProviders");

        migrationBuilder.DropTable(
            name: "AIManagementDocumentChunks");

        migrationBuilder.DropTable(
            name: "AIManagementMcpServers");

        migrationBuilder.DropTable(
            name: "AIManagementWorkspaceDataSources");

        migrationBuilder.DropTable(
            name: "AIManagementWorkspaceMcpServers");

        migrationBuilder.DropTable(
            name: "AppBooks");

        migrationBuilder.DropTable(
            name: "ChatConversations");

        migrationBuilder.DropTable(
            name: "ChatUserMessages");

        migrationBuilder.DropTable(
            name: "ChatUsers");

        migrationBuilder.DropTable(
            name: "CmsBlogFeatures");

        migrationBuilder.DropTable(
            name: "CmsBlogPosts");

        migrationBuilder.DropTable(
            name: "CmsBlogs");

        migrationBuilder.DropTable(
            name: "CmsComments");

        migrationBuilder.DropTable(
            name: "CmsEntityTags");

        migrationBuilder.DropTable(
            name: "CmsFaqGroups");

        migrationBuilder.DropTable(
            name: "CmsFaqQuestions");

        migrationBuilder.DropTable(
            name: "CmsFaqSections");

        migrationBuilder.DropTable(
            name: "CmsGlobalResources");

        migrationBuilder.DropTable(
            name: "CmsMediaDescriptors");

        migrationBuilder.DropTable(
            name: "CmsMenuItems");

        migrationBuilder.DropTable(
            name: "CmsNewsletterPreferences");

        migrationBuilder.DropTable(
            name: "CmsPageFeedbacks");

        migrationBuilder.DropTable(
            name: "CmsPageFeedbackSettings");

        migrationBuilder.DropTable(
            name: "CmsPages");

        migrationBuilder.DropTable(
            name: "CmsPollOptions");

        migrationBuilder.DropTable(
            name: "CmsPollUserVotes");

        migrationBuilder.DropTable(
            name: "CmsRatings");

        migrationBuilder.DropTable(
            name: "CmsShortenedUrls");

        migrationBuilder.DropTable(
            name: "CmsTags");

        migrationBuilder.DropTable(
            name: "CmsUserMarkedItems");

        migrationBuilder.DropTable(
            name: "CmsUserReactions");

        migrationBuilder.DropTable(
            name: "FmFileDescriptors");

        migrationBuilder.DropTable(
            name: "AbpBlobContainers");

        migrationBuilder.DropTable(
            name: "AbpEntityChanges");

        migrationBuilder.DropTable(
            name: "AbpOrganizationUnits");

        migrationBuilder.DropTable(
            name: "AbpRoles");

        migrationBuilder.DropTable(
            name: "AbpUsers");

        migrationBuilder.DropTable(
            name: "AIManagementWorkspaces");

        migrationBuilder.DropTable(
            name: "AppAuthors");

        migrationBuilder.DropTable(
            name: "ChatMessages");

        migrationBuilder.DropTable(
            name: "CmsUsers");

        migrationBuilder.DropTable(
            name: "CmsNewsletterRecords");

        migrationBuilder.DropTable(
            name: "CmsPolls");

        migrationBuilder.DropTable(
            name: "FmDirectoryDescriptors");

        migrationBuilder.DropTable(
            name: "AbpAuditLogs");
    }
}
