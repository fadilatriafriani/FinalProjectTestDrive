<%@ Page Title="Fast & Easy" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FastSimple.aspx.cs" Inherits="HandsOnLab.WebFormClient.FastSimple" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Google Font -->
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@400;600;700&display=swap" rel="stylesheet" />

    <style>
        body, html {
            margin: 0;
            padding: 0;
            font-family: 'Poppins', sans-serif;
            background-color: #154c79;
            color: #ffffff;
        }

        .full-page {
            min-height: 90vh;
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            text-align: center;
            padding: 40px 20px;
        }

        .full-page h1 {
            font-size: 2.8rem;
            font-weight: 700;
            margin-bottom: 20px;
        }

        .full-page p {
            font-size: 1.2rem;
            max-width: 700px;
            margin-bottom: 30px;
            color: #e0e7f1;
            line-height: 1.6;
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
    </style>

    <div class="full-page">
        <h1>Fast & Easy Test Drive Booking</h1>
        <p>
            Requesting a test drive has never been simpler. Our streamlined online form allows you to submit your request in just a few clicks — no need to visit the dealership in person.
        </p>
        <p>
            Save time and avoid hassle with our fast, user-friendly process. Get ready to experience your dream car with minimal effort and maximum convenience.
        </p>

        <a href="Default.aspx" class="back-link">Back to Home</a>
    </div>

</asp:Content>
