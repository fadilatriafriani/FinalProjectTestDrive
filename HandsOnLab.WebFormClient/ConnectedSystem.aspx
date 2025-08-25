<%@ Page Title="Connected Dealers" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ConnectedSystem.aspx.cs" Inherits="HandsOnLab.WebFormClient.ConnectedSystem" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Google Fonts & Font Awesome -->
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@400;600;700&display=swap" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" rel="stylesheet" />

    <style>
        body, html {
            margin: 0;
            padding: 0;
            font-family: 'Poppins', sans-serif;
            background-color: #154c79;
            color: #ffffff;
        }

        .dealer-page {
            min-height: 90vh;
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            text-align: center;
            padding: 40px 20px;
        }

        .dealer-page h1 {
            font-size: 2.8rem;
            font-weight: 700;
            margin-bottom: 30px;
        }

        .dealer-grid {
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
            gap: 30px;
            margin-bottom: 40px;
        }

        .dealer-box {
            background-color: rgba(255, 255, 255, 0.08);
            padding: 25px;
            border-radius: 16px;
            width: 160px;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.2);
            transition: transform 0.2s ease, box-shadow 0.3s ease;
        }

        .dealer-box i {
            font-size: 2.5rem;
            margin-bottom: 12px;
            color: #ffffff;
        }

        .dealer-box:hover {
            transform: translateY(-5px);
            box-shadow: 0 10px 20px rgba(0, 0, 0, 0.3);
        }

        .dealer-box span {
            font-size: 1rem;
            font-weight: 500;
            display: block;
            color: #e0e7f1;
        }

        .back-link {
            background-color: #ffffff;
            color: #154c79;
            padding: 12px 28px;
            border-radius: 30px;
            font-weight: 600;
            font-size: 1rem;
            text-decoration: none;
            transition: background-color 0.3s ease;
        }

        .back-link:hover {
            background-color: #f0f0f0;
            color: #103c60;
        }

        @media (max-width: 768px) {
            .dealer-box {
                width: 120px;
                padding: 20px;
            }

            .dealer-box i {
                font-size: 2rem;
            }

            .dealer-box span {
                font-size: 0.9rem;
            }
        }
    </style>

    <div class="dealer-page">
        <h1>Connected Dealership Partners</h1>

        <div class="dealer-grid">
            <div class="dealer-box">
                <i class="fas fa-store"></i>
                <span>Dealer A</span>
            </div>
            <div class="dealer-box">
                <i class="fas fa-store"></i>
                <span>Dealer B</span>
            </div>
            <div class="dealer-box">
                <i class="fas fa-store"></i>
                <span>Dealer C</span>
            </div>
            <div class="dealer-box">
                <i class="fas fa-store"></i>
                <span>Dealer D</span>
            </div>
            <div class="dealer-box">
                <i class="fas fa-store"></i>
                <span>Dealer E</span>
            </div>
        </div>

        <a href="Default.aspx" class="back-link">Back to Home</a>
    </div>

</asp:Content>
