#!/bin/bash
# Script para garantir que o banco esteja inicializado
# Este script é executado automaticamente pela API no startup

echo "Aguardando SQL Server ficar disponível..."
sleep 10

echo "Migrations serão aplicadas automaticamente pela API no startup."

