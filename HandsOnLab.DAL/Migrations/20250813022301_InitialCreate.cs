using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HandsOnLab.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Car",
                columns: table => new
                {
                    CarModelID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Year = table.Column<short>(type: "smallint", nullable: false),
                    BasePrice = table.Column<long>(type: "bigint", nullable: false),
                    Color = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Car__C585C36F8132F3C6", x => x.CarModelID);
                });

            migrationBuilder.CreateTable(
                name: "Customer",
                columns: table => new
                {
                    CustomerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Gender = table.Column<string>(type: "char(1)", unicode: false, fixedLength: true, maxLength: 1, nullable: true),
                    Phone = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Customer__A4AE64B8BDE861A5", x => x.CustomerID);
                });

            migrationBuilder.CreateTable(
                name: "Dealer",
                columns: table => new
                {
                    DealerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DealerName = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    Location = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Dealer__CA2F8E9234EE48BD", x => x.DealerID);
                });

            migrationBuilder.CreateTable(
                name: "LOI",
                columns: table => new
                {
                    LOIID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FixPrice = table.Column<long>(type: "bigint", nullable: false),
                    Discount = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    Deposit = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__LOI__E21E1B6C723988DC", x => x.LOIID);
                });

            migrationBuilder.CreateTable(
                name: "Visitor",
                columns: table => new
                {
                    VisitorID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VisitorName = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Gender = table.Column<string>(type: "char(1)", unicode: false, fixedLength: true, maxLength: 1, nullable: true),
                    Phone = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Visitor__B121AFA82E1227E2", x => x.VisitorID);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DealerCar",
                columns: table => new
                {
                    DealerCarID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DealerID = table.Column<int>(type: "int", nullable: false),
                    CarModelID = table.Column<int>(type: "int", nullable: false),
                    Stock = table.Column<long>(type: "bigint", nullable: false),
                    DisplayPrice = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DealerCa__7DD0B566A52EF3A6", x => x.DealerCarID);
                    table.ForeignKey(
                        name: "FK__DealerCar__CarMo__46E78A0C",
                        column: x => x.CarModelID,
                        principalTable: "Car",
                        principalColumn: "CarModelID");
                    table.ForeignKey(
                        name: "FK__DealerCar__Deale__45F365D3",
                        column: x => x.DealerID,
                        principalTable: "Dealer",
                        principalColumn: "DealerID");
                });

            migrationBuilder.CreateTable(
                name: "SalesPerson",
                columns: table => new
                {
                    SalesPersonID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SalesName = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Gender = table.Column<string>(type: "char(1)", unicode: false, fixedLength: true, maxLength: 1, nullable: true),
                    DealerID = table.Column<int>(type: "int", nullable: true),
                    Email = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    Phone = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__SalesPer__7A591C18D57CED89", x => x.SalesPersonID);
                    table.ForeignKey(
                        name: "FK__SalesPers__Deale__4AB81AF0",
                        column: x => x.DealerID,
                        principalTable: "Dealer",
                        principalColumn: "DealerID");
                });

            migrationBuilder.CreateTable(
                name: "VisitorFeedback",
                columns: table => new
                {
                    FeedbackID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VisitorID = table.Column<int>(type: "int", nullable: false),
                    FeedbackDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    FeedbackText = table.Column<string>(type: "varchar(max)", unicode: false, nullable: false),
                    RelatedActivity = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    RelatedActivityID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__VisitorF__6A4BEDF6E6532231", x => x.FeedbackID);
                    table.ForeignKey(
                        name: "FK__VisitorFe__Visit__72C60C4A",
                        column: x => x.VisitorID,
                        principalTable: "Visitor",
                        principalColumn: "VisitorID");
                });

            migrationBuilder.CreateTable(
                name: "Agreement",
                columns: table => new
                {
                    AgreementID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerID = table.Column<int>(type: "int", nullable: false),
                    DealerCarID = table.Column<int>(type: "int", nullable: false),
                    SalesPersonID = table.Column<int>(type: "int", nullable: false),
                    LOIID = table.Column<int>(type: "int", nullable: true),
                    VIN = table.Column<string>(type: "varchar(17)", unicode: false, maxLength: 17, nullable: false),
                    AgreementDate = table.Column<DateOnly>(type: "date", nullable: false),
                    IsCredit = table.Column<bool>(type: "bit", nullable: false),
                    CreditNominal = table.Column<long>(type: "bigint", nullable: true),
                    CreditPeriod = table.Column<int>(type: "int", nullable: true),
                    InterestRate = table.Column<decimal>(type: "decimal(6,3)", nullable: true),
                    Instalment = table.Column<long>(type: "bigint", nullable: true),
                    CreditStatus = table.Column<bool>(type: "bit", nullable: false),
                    PaymentStatus = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Agreemen__0A309D2397296BBB", x => x.AgreementID);
                    table.ForeignKey(
                        name: "FK__Agreement__Custo__6477ECF3",
                        column: x => x.CustomerID,
                        principalTable: "Customer",
                        principalColumn: "CustomerID");
                    table.ForeignKey(
                        name: "FK__Agreement__Deale__656C112C",
                        column: x => x.DealerCarID,
                        principalTable: "DealerCar",
                        principalColumn: "DealerCarID");
                    table.ForeignKey(
                        name: "FK__Agreement__LOIID__6754599E",
                        column: x => x.LOIID,
                        principalTable: "LOI",
                        principalColumn: "LOIID");
                    table.ForeignKey(
                        name: "FK__Agreement__Sales__66603565",
                        column: x => x.SalesPersonID,
                        principalTable: "SalesPerson",
                        principalColumn: "SalesPersonID");
                });

            migrationBuilder.CreateTable(
                name: "ConsultHistory",
                columns: table => new
                {
                    ConsultID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VisitorID = table.Column<int>(type: "int", nullable: false),
                    DealerCarID = table.Column<int>(type: "int", nullable: true),
                    SalesPersonID = table.Column<int>(type: "int", nullable: false),
                    Budget = table.Column<long>(type: "bigint", nullable: false),
                    DateConsult = table.Column<DateOnly>(type: "date", nullable: false),
                    Note = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ConsultH__28859B1578A98916", x => x.ConsultID);
                    table.ForeignKey(
                        name: "FK__ConsultHi__Deale__52593CB8",
                        column: x => x.DealerCarID,
                        principalTable: "DealerCar",
                        principalColumn: "DealerCarID");
                    table.ForeignKey(
                        name: "FK__ConsultHi__Sales__534D60F1",
                        column: x => x.SalesPersonID,
                        principalTable: "SalesPerson",
                        principalColumn: "SalesPersonID");
                    table.ForeignKey(
                        name: "FK__ConsultHi__Visit__5165187F",
                        column: x => x.VisitorID,
                        principalTable: "Visitor",
                        principalColumn: "VisitorID");
                });

            migrationBuilder.CreateTable(
                name: "TestDrive",
                columns: table => new
                {
                    TestDriveID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VisitorID = table.Column<int>(type: "int", nullable: false),
                    DealerCarID = table.Column<int>(type: "int", nullable: false),
                    SalesPersonID = table.Column<int>(type: "int", nullable: false),
                    DateTestDrive = table.Column<DateTime>(type: "datetime", nullable: false),
                    Status = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false, defaultValue: "Pending"),
                    Note = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TestDriv__BF98EF729629CF12", x => x.TestDriveID);
                    table.ForeignKey(
                        name: "FK__TestDrive__Deale__59063A47",
                        column: x => x.DealerCarID,
                        principalTable: "DealerCar",
                        principalColumn: "DealerCarID");
                    table.ForeignKey(
                        name: "FK__TestDrive__Sales__59FA5E80",
                        column: x => x.SalesPersonID,
                        principalTable: "SalesPerson",
                        principalColumn: "SalesPersonID");
                    table.ForeignKey(
                        name: "FK__TestDrive__Visit__5812160E",
                        column: x => x.VisitorID,
                        principalTable: "Visitor",
                        principalColumn: "VisitorID");
                });

            migrationBuilder.CreateTable(
                name: "WarrantyRegistration",
                columns: table => new
                {
                    WarrantyID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AgreementID = table.Column<int>(type: "int", nullable: false),
                    PurchaseDate = table.Column<DateOnly>(type: "date", nullable: false),
                    WarrantyPeriodMonths = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Warranty__2ED318F33953C5DD", x => x.WarrantyID);
                    table.ForeignKey(
                        name: "FK__WarrantyR__Agree__6B24EA82",
                        column: x => x.AgreementID,
                        principalTable: "Agreement",
                        principalColumn: "AgreementID");
                });

            migrationBuilder.CreateTable(
                name: "WarrantyClaim",
                columns: table => new
                {
                    ClaimID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarrantyID = table.Column<int>(type: "int", nullable: false),
                    IssueReported = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true),
                    ServiceCenter = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    RepairDate = table.Column<DateOnly>(type: "date", nullable: true),
                    RepairCost = table.Column<long>(type: "bigint", nullable: true),
                    ClaimStatus = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    UpdatedDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Warranty__EF2E13BB3DA9F36B", x => x.ClaimID);
                    table.ForeignKey(
                        name: "FK__WarrantyC__Warra__6EF57B66",
                        column: x => x.WarrantyID,
                        principalTable: "WarrantyRegistration",
                        principalColumn: "WarrantyID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Agreement_CustomerID",
                table: "Agreement",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "IX_Agreement_DealerCarID",
                table: "Agreement",
                column: "DealerCarID");

            migrationBuilder.CreateIndex(
                name: "IX_Agreement_SalesPersonID",
                table: "Agreement",
                column: "SalesPersonID");

            migrationBuilder.CreateIndex(
                name: "UQ__Agreemen__C5DF234CDF5F110B",
                table: "Agreement",
                column: "VIN",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__Agreemen__E21E1B6D8B38D2A5",
                table: "Agreement",
                column: "LOIID",
                unique: true,
                filter: "[LOIID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultHistory_DealerCarID",
                table: "ConsultHistory",
                column: "DealerCarID");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultHistory_SalesPersonID",
                table: "ConsultHistory",
                column: "SalesPersonID");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultHistory_VisitorID",
                table: "ConsultHistory",
                column: "VisitorID");

            migrationBuilder.CreateIndex(
                name: "IX_DealerCar_CarModelID",
                table: "DealerCar",
                column: "CarModelID");

            migrationBuilder.CreateIndex(
                name: "IX_DealerCar_DealerID",
                table: "DealerCar",
                column: "DealerID");

            migrationBuilder.CreateIndex(
                name: "IX_SalesPerson_DealerID",
                table: "SalesPerson",
                column: "DealerID");

            migrationBuilder.CreateIndex(
                name: "IX_TestDrive_DealerCarID",
                table: "TestDrive",
                column: "DealerCarID");

            migrationBuilder.CreateIndex(
                name: "IX_TestDrive_SalesPersonID",
                table: "TestDrive",
                column: "SalesPersonID");

            migrationBuilder.CreateIndex(
                name: "IX_TestDrive_VisitorID",
                table: "TestDrive",
                column: "VisitorID");

            migrationBuilder.CreateIndex(
                name: "IX_VisitorFeedback_VisitorID",
                table: "VisitorFeedback",
                column: "VisitorID");

            migrationBuilder.CreateIndex(
                name: "IX_WarrantyClaim_WarrantyID",
                table: "WarrantyClaim",
                column: "WarrantyID");

            migrationBuilder.CreateIndex(
                name: "IX_WarrantyRegistration_AgreementID",
                table: "WarrantyRegistration",
                column: "AgreementID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "ConsultHistory");

            migrationBuilder.DropTable(
                name: "TestDrive");

            migrationBuilder.DropTable(
                name: "VisitorFeedback");

            migrationBuilder.DropTable(
                name: "WarrantyClaim");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Visitor");

            migrationBuilder.DropTable(
                name: "WarrantyRegistration");

            migrationBuilder.DropTable(
                name: "Agreement");

            migrationBuilder.DropTable(
                name: "Customer");

            migrationBuilder.DropTable(
                name: "DealerCar");

            migrationBuilder.DropTable(
                name: "LOI");

            migrationBuilder.DropTable(
                name: "SalesPerson");

            migrationBuilder.DropTable(
                name: "Car");

            migrationBuilder.DropTable(
                name: "Dealer");
        }
    }
}
