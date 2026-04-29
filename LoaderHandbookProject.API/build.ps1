#!/bin/bash

dotnet publish LoaderHandbookProject.API -c Release -o out

cd LoaderHandbookProject.ClientsApp.loader-handbook-frontend
npm install
npm run build
cd ..

mkdir -p LoaderHandbookProject.API/wwwroot
cp -r LoaderHandbookProject.ClientsApp.loader-handbook-frontend/dist/* LoaderHandbookProject.API/wwwroot/