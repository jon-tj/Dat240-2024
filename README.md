# Pictify - Image Guessing Game

## Overview
**Pictify**, the Guessing Game is an interactive application designed to explore human perception and object recognition through images. Players alternate between roles as the Proposer and the Guesser, uncovering image segments and making guesses. 
The game serves as a Game with a Purpose (GWAP), aiming to collect data on how humans identify key features of objects within images. 
It can be played in single-player mode (against an Oracle) or multiplayer mode. The collected data can then be compared to machine learning models for analysis.

As a Game with a Purpose (GWAP), Pictify not only provides entertainment but also contributes to research by collecting valuable data on human object recognition patterns. 
This data can be compared against machine learning models to better understand human vs. artificial perception.

## Installation

### Prerequisites
- Docker Desktop ([download here](https://www.docker.com/get-started))

### Setup Steps

1. Clone the repository:
   ```bash
   git clone https://github.com/dat240-2024/HenKolKvaSeeVag.git
   cd HenKolKvaSeeVag
   ```

2. Generate a JWT signing key:

   **For Linux/Mac/Git Bash:**
   ```bash
   openssl rand -base64 48
   ```

   **For Windows PowerShell:**
   ```powershell
   [Convert]::ToBase64String((1..36|%{[byte](Get-Random -Max 256)}))
   ```

   Save this key securely - it's used for authentication. If lost, all existing user sessions will be invalidated.

3. Start the application:
   ```bash
   JWT_KEY=YOUR_JWT_KEY docker-compose up
   ```
   Replace `YOUR_JWT_KEY` with the key generated in step 2.

   **For Windows:**
      The docker-compose.yml file contains the JWT_KEY. This is where you put the key on windows. Remember to open up docker :)
      Then in the console, simply run > docker-compose up

   The application is then opened at:
      http://localhost:5005/


## Security Note
The JWT key is crucial for secure user authentication. Never commit it to version control or share it publicly.


## File structure. 

- Pictify 
   - Features
      - imageGuessingGame 
      - Images 
      - Leaderboard 
      - Users 
- Pictify.Web 
   - Config 
   - Controllers 
   - db
      - images 
      - app.db
   - Hubs
   - Pages
- Pictify.Tests
   -Features 
   - SharedKarnel

- ProjectInfo
