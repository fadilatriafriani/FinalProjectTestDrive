<%@ Page Title="Test Drive" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" Async="true"
    CodeBehind="TestDriveForm.aspx.cs" Inherits="HandsOnLab.WebFormClient.TestDriveForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        main {
            padding: 40px 0;
        }

        body, html {
            background: #154c79;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            margin: 0;
            padding: 0;
        }

        .page-title {
            text-align: center;
            font-size: 40px;
            color: #ffffff;
            font-weight: 700;
            margin-bottom: 20px;
        }

        .page-subtitle {
            text-align: center;
            max-width: 900px;
            margin: 0 auto 40px;
            padding: 0 20px;
            font-size: 20px;
            color: #e0e0e0;
            line-height: 1.6;
        }

        .form-container {
            max-width: 900px;
            margin: 0 auto 60px;
            background-color: #f0f2f5; /* abu terang */
            padding: 40px;
            border-radius: 14px;
            box-shadow: 0 8px 20px rgba(0, 0, 0, 0.2);
            border-left: 8px solid #0b3c63;
        }

        }

        h4 {
            margin-bottom: 25px;
            color: #0b3c63;
            border-bottom: 2px solid #ccc;
            padding-bottom: 8px;
            font-weight: 700;
            font-size: 22px;
        }

        .form-group {
            display: flex;
            align-items: center;
            margin-bottom: 22px;
            gap: 16px;
        }

        label {
            flex: 0 0 160px;
            font-weight: 600;
            color: #003366;
        }

        .form-control,
        .form-select {
            flex: 1 1 auto;
            min-width: 600px;
            padding: 10px 14px;
            font-size: 16px;
            border-radius: 6px;
            border: 1px solid #ccc;
            background-color: #fff;
            color: #333;
            transition: border-color 0.3s ease, box-shadow 0.3s ease;
        }

            .form-control:focus,
            .form-select:focus {
                border-color: #154c79;
                box-shadow: 0 0 8px rgba(21, 76, 121, 0.4);
                outline: none;
            }

        .btn {
            min-width: 160px;
            padding: 12px 26px;
            font-size: 17px;
            border-radius: 8px;
            cursor: pointer;
            border: none;
            background-color: #154c79;
            color: #fff;
            box-shadow: 0 4px 12px rgba(21, 76, 121, 0.5);
            transition: all 0.3s ease;
        }

            .btn:hover {
                background-color: #0d3b5f;
                transform: translateY(-2px);
            }

        .text-center {
            text-align: center;
        }

        @media (max-width: 600px) {
            .form-group {
                flex-direction: column;
                align-items: stretch;
            }

            label {
                flex: none;
                width: 100%;
            }

            .form-control,
            .form-select {
                min-width: auto;
                width: 100%;
            }
        }

        .alert-danger {
            background-color: #f8d7da;
            color: #721c24;
            padding: 12px;
            border-radius: 6px;
            margin-bottom: 18px;
            border: 1px solid #f5c6cb;
        }

        .alert-success {
            background-color: #d4edda;
            color: #155724;
            padding: 12px;
            border-radius: 6px;
            margin-bottom: 18px;
            border: 1px solid #c3e6cb;
        }
    </style>

    <main>
        <div class="page-title">Test Drive Registration</div>
        <div class="page-subtitle">
            <p>Take the wheel and feel the thrill — book your test drive today!</p>
            <p>Fill out the form below and let us help you experience the car you've been dreaming of.</p>
        </div>

        <div class="form-container">
            <asp:Literal ID="ltMessage" runat="server" />

            <h4>Personal Information</h4>
            <div class="form-group">
                <label for="txtVisitorName">Full Name</label>
                <asp:TextBox ID="txtVisitorName" runat="server" CssClass="form-control" placeholder="Enter your full name" />
            </div>
            <div class="form-group">
                <label for="ddlGender">Gender</label>
                <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
                    <asp:ListItem Text="-- Select Gender --" Value="" />
                    <asp:ListItem Text="Male" Value="M" />
                    <asp:ListItem Text="Female" Value="F" />
                </asp:DropDownList>
            </div>
            <div class="form-group">
                <label for="txtPhone">Phone</label>
                <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="e.g. 08123456789" />
            </div>
            <div class="form-group">
                <label for="txtEmail">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="your.email@example.com" />
            </div>

            <h4>Test Drive Details</h4>
            <div class="form-group">
                <label for="ddlDealer">Dealer Location</label>
                <asp:DropDownList ID="ddlDealer" runat="server" AutoPostBack="true"
                    OnSelectedIndexChanged="ddlDealer_SelectedIndexChanged" CssClass="form-select" />
            </div>
            <div class="form-group">
                <label for="ddlDealerCar">Car Model</label>
                <asp:DropDownList ID="ddlDealerCar" runat="server" CssClass="form-select" />
            </div>
            <div class="form-group">
                <label for="txtDateTestDrive">Preferred Date</label>
                <asp:TextBox ID="txtDateTestDrive" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="form-group">
                <label for="txtNote">Additional Notes</label>
                <asp:TextBox ID="txtNote" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" placeholder="e.g. Preferred time, special requests, etc." />
            </div>

            <div class="text-center">
                <asp:Button ID="btnSubmit" runat="server" CssClass="btn" Text="Book Test Drive" OnClick="btnSubmit_Click" />
            </div>

            <div class="text-center" style="margin-top: 20px;">
                <a href="Default.aspx" class="btn" style="text-decoration: none;">Back to Home</a>
            </div>
        </div>
    </main>
</asp:Content>
