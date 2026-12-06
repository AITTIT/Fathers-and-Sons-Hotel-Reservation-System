pipeline {
    tools {
        dotnetsdk 'dotnet9'
    }
    
    agent { label 'linux' }

    options {
        skipDefaultCheckout()
        timeout(time: 15, unit: 'MINUTES')
    }

    triggers {
        pollSCM('H/15 * * * *')
    }

    stages {
        stage('Checkout') {
            steps {
                checkout scm
            }
        }

        stage('Build backend') {
            steps {
                sh 'dotnet build ./backend/HotelReservation.Api.Tests/HotelReservation.Api.Tests.csproj --configuration Release'
            }
        }

        stage('Run integration tests') {
            steps {
                sh 'dotnet test ./backend/HotelReservation.Api.Tests/HotelReservation.Api.Tests.csproj --configuration Release --no-build'
            }
        }
    }
}
