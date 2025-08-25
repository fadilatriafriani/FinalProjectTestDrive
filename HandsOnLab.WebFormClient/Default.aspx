<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="HandsOnLab.WebFormClient._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Google Font -->
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@400;600;700&display=swap" rel="stylesheet" />

    <style>
        body, html {
            margin: 0;
            padding: 0;
            font-family: 'Poppins', sans-serif;
            background-color: #154c79;
        }

        .landing-page {
            height: 100vh;
            width: 100%;
            /*  background-color: #154c79;*/
            color: #ffffff;
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            text-align: center;
            padding: 30px 20px;
            overflow: hidden;
        }

            .landing-page h1 {
                font-size: 3rem;
                font-weight: 700;
                margin-bottom: 15px;
            }

            .landing-page p {
                font-size: 1.2rem;
                max-width: 700px;
                margin-bottom: 35px;
            }

        .cta-button {
            background: #ffffff;
            color: #154c79;
            border: none;
            padding: 14px 28px;
            border-radius: 30px;
            font-weight: 600;
            font-size: 1rem;
            text-decoration: none;
            transition: 0.3s;
        }

            .cta-button:hover {
                background: #f0f0f0;
                color: #103c60;
                text-decoration: none;
            }

        .feature-section {
            display: flex;
            flex-wrap: wrap;
            justify-content: center;
            margin-top: 50px;
            gap: 25px;
        }

        .feature-box {
            background-color: rgba(255, 255, 255, 0.1);
            padding: 20px;
            border-radius: 16px;
            width: 280px;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.2);
            backdrop-filter: blur(8px);
            color: #ffffff;
            transition: box-shadow 0.3s ease, transform 0.2s ease; /* <== Tambahkan ini */
        }

            .feature-box h3 {
                font-size: 1.25rem;
                font-weight: 600;
                margin-bottom: 10px;
                color: #ffffff;
            }

            .feature-box p {
                font-size: 0.95rem;
                color: #dddddd;
            }

        .feature-box-link {
            text-decoration: none;
            color: inherit;
        }

            .feature-box-link:hover,
            .feature-box-link:focus,
            .feature-box-link:active {
                text-decoration: none;
                color: inherit;
            }

                .feature-box-link:hover .feature-box {
                    box-shadow: 0 10px 20px rgba(0, 0, 0, 0.3);
                    transform: translateY(-6px);
                    cursor: pointer;
                }

                .feature-box-link:active .feature-box {
                    box-shadow: 0 4px 8px rgba(0, 0, 0, 0.4);
                    transform: translateY(-2px);
                }

        @media (max-width: 768px) {
            .landing-page h1 {
                font-size: 2.2rem;
            }

            .feature-box {
                width: 90%;
            }
        }
    </style>

    <main>
        <div class="landing-page">
            <h1>Request Your Test Drive</h1>
            <p>Experience your dream car with ease. Submit your test drive request online — fast, simple, and convenient.</p>
            <a class="cta-button" href="https://localhost:44398/TestDriveForm">Request a Test Drive</a>

            <div class="feature-section">
                <a href="https://localhost:44398/FastSimple" class="feature-box-link">
                    <div class="feature-box">
                        <h3>Fast & Simple</h3>
                        <p>Submit your test drive request in just a few clicks without visiting the dealer.</p>
                    </div>
                </a>
                <a href="https://localhost:44398/CarOptions" class="feature-box-link">
                    <div class="feature-box">
                        <h3>Wide Car Options</h3>
                        <p>Explore multiple car models available for test drive to suit your preferences.</p>
                    </div>
                </a>
                <a href="https://localhost:44398/ConnectedSystem" class="feature-box-link">
                    <div class="feature-box">
                        <h3>Connected System</h3>
                        <p>Integrated with our official dealership partners for efficient scheduling.</p>
                    </div>
                </a>
            </div>
        </div>
    </main>

</asp:Content>
