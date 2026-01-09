<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="OnlineArtGallery.Home" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="home-content fade-in">
        <h2>Welcome to the Online Art Gallery</h2>
        <p class="intro-text">
            Discover a vibrant collection of creative artworks created by talented artists.
            Our platform connects art lovers with original and inspiring creations.
        </p>

        <div class="vision-mission">
            <div class="card">
                <h3>🎨 Our Vision</h3>
                <p>
                    To become a global digital platform that empowers artists
                    and promotes creativity through technology.
                </p>
            </div>

            <div class="card">
                <h3>🎭 Our Mission</h3>
                <p>
                    To provide artists with an easy and secure way to showcase their artwork
                    and connect with art enthusiasts worldwide.
                </p>
            </div>
        </div>

        <a href="Gallery.aspx" class="btn-primary">Explore Gallery</a>
    </div>
</asp:Content>
