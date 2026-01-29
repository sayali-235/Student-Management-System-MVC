using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentManagementSystemWithDatabase.Migrations
{
    public partial class newdb : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1a2b3c4d-1234-4444-3333-888855556666",
                column: "ConcurrencyStamp",
                value: "fde25006-61b4-4aa0-86e7-85ed7375f75b");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1b2c4d5e-7777-6766-9999-100011112222",
                column: "ConcurrencyStamp",
                value: "4136d643-1434-4009-bf54-aa62db2282c3");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5a6b7c8d-2222-3333-3333-444455556666",
                column: "ConcurrencyStamp",
                value: "36003bb4-863e-43f6-b716-97bf13ac1093");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "156053g5-e593-4e67-a793-6f1aa23c1f6b",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e64b44ec-d277-46cc-bbf0-77349d59bbf0", "AQAAAAEAACcQAAAAELhjFr0MDan6qnC5qZ536FUQf+2/YEE8/uZ+Wxrl/l+xP+izuZEHGpG+6q9OY4gXUw==", "e2eac1e3-fbde-40aa-8bb4-2323f7ea8cae" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "156205d5-c590-4e42-d278-2f1aa21c1f6b",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "5c0c8ac6-b404-426c-9dc9-37e698cbc56c", "AQAAAAEAACcQAAAAEH6K3pIY9n74aV8zD7el98kTullAXie0f1p41loJfmzqExyeeGQOwJnLBcv97W/Wlw==", "5d5d7c3f-fff8-4024-bb25-0fda3a77d25e" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "156423d5-e893-4e42-a233-6f1aa35c1f6b",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "c0ee5b1f-8b96-43f2-8a0e-73ca0763936a", "AQAAAAEAACcQAAAAEHzTUss9wu2fHlxcQ5qDs0RDVTllPRDl+5E8OTk2x+RYbmKMQ0h0ER5HihmaItysnQ==", "4ef1ff19-8ab9-483b-a4f7-f8e309190fd9" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "200055d5-c854-4d42-b793-6h1aa21c1f6b",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "c6b81c00-b0e3-4a83-ab28-405304523c64", "AQAAAAEAACcQAAAAEPymTdUqwbpHh2Y2Wkv12Jz3R9+mazLo9TeZG/5f2QZ7ePoB1iEZyFr2R+MhAwSg1g==", "6b225187-0336-467d-be33-9230a3a6609e" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "236223d5-e507-4e42-a793-6f1dd64g1f6a",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a1d134f1-31ae-49f3-bbac-b577ccb8d8d9", "AQAAAAEAACcQAAAAEGBOqJAzetsaiQKfN+HYA0ocjE7aMugp+Af2r5MQbkhru/o6wDbDRudDfApl7NZuug==", "50c8bbbd-a66b-4f43-8945-e505ff6994ca" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1a2b3c4d-1234-4444-3333-888855556666",
                column: "ConcurrencyStamp",
                value: "6a0445f8-0228-4bb2-b9b7-ad9300b6c823");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1b2c4d5e-7777-6766-9999-100011112222",
                column: "ConcurrencyStamp",
                value: "3cd19a14-2569-4a5c-8635-95fda1d5f7e4");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5a6b7c8d-2222-3333-3333-444455556666",
                column: "ConcurrencyStamp",
                value: "6f742519-88a5-4400-aa02-b2b82377fd75");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "156053g5-e593-4e67-a793-6f1aa23c1f6b",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "631c9fc4-70bd-4de5-901a-5685c77a05eb", "AQAAAAEAACcQAAAAEJfEh12M8LSmOsCoyklCL1kwiEW54yrSEdSltFqNybUWrKcVW9jpFx+Nu7t+d0ZRww==", "591b7368-9e17-4ee3-abcc-095ad30da713" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "156205d5-c590-4e42-d278-2f1aa21c1f6b",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "40a342b9-b74a-421e-84d5-024b9d7ad26b", "AQAAAAEAACcQAAAAENJbyHEfYROzBIeLq6J8m1ylP/75R9ffj7rLVVCrjom6z1saa/QvSCZHRKAjMsZTiA==", "a1c8fee1-a4bc-41ba-9a9c-d5661be04ff5" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "156423d5-e893-4e42-a233-6f1aa35c1f6b",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "c00f6e86-b1df-4fdd-99b6-35bb86a361c8", "AQAAAAEAACcQAAAAEO6Rbr6gOtFzUNA9GcuQ9kXbWjftmAEq92nYnd9XDu+5Jy0Hwuk18Nvu7GmWMjLLLw==", "72ed59b9-3e66-4a44-85d0-812a4ba9a103" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "200055d5-c854-4d42-b793-6h1aa21c1f6b",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "55a20318-f8ee-45ee-bcbf-5e87cfff22f3", "AQAAAAEAACcQAAAAEFIrOIIK0hrGSwhddku8IP2Y/z6LP7l62J04Yw6bp21yVFBz8X1nWMJ1hmmnf4tRXw==", "606580dc-5b20-47f6-b11d-154f8fed7015" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "236223d5-e507-4e42-a793-6f1dd64g1f6a",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "718960c6-627a-4ffc-b0b4-5843228ebd3d", "AQAAAAEAACcQAAAAEDLTps8jgFr5hUlvhisbbA+Q9iVkS2RPVtUl3TCTw1f1ppVE3XL8p+luwyS3gah36A==", "080470ad-9489-4309-abba-4d483112fc90" });
        }
    }
}
