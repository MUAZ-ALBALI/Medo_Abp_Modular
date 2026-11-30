#!/bin/bash

if [[ ! -d certs ]]
then
    mkdir certs
    cd certs/
    if [[ ! -f localhost.pfx ]]
    then
        dotnet dev-certs https -v -ep localhost.pfx -p 9c072e36-ad46-407a-bb7b-3d65cb1b6c39 -t
    fi
    cd ../
fi

docker-compose up -d
