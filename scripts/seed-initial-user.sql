-- Script para criar usuário inicial (Director)
-- NOTA: Este script não é mais necessário - o usuário é criado automaticamente pela API no startup
-- Este arquivo é mantido apenas para referência

-- O usuário inicial é criado automaticamente quando a API inicia pela primeira vez
-- Credenciais:
-- Email: admin@company.com
-- Senha: Ch@lleng3
-- Hash BCrypt: $2y$10$lFFsen3lWllRfyJIsbPoiemSVPZqk8EwaEkl7H/GKaI6AlqtD.Maq
-- Role: Director

-- Se você precisar criar manualmente (não recomendado), use:
USE CompanyEmployees;
GO

IF NOT EXISTS (SELECT 1 FROM Employees WHERE Email = 'admin@company.com')
BEGIN
    INSERT INTO Employees (Id, FirstName, LastName, Email, DocumentNumber, BirthDate, PasswordHash, RoleLevel, CreatedAt)
    VALUES (
        NEWID(),
        'Admin',
        'Director',
        'admin@company.com',
        '00000000000',
        '1990-01-01',
        '$2y$10$lFFsen3lWllRfyJIsbPoiemSVPZqk8EwaEkl7H/GKaI6AlqtD.Maq',
        3, -- Director
        GETUTCDATE()
    );
    PRINT 'Initial admin user created.';
END
ELSE
BEGIN
    PRINT 'Initial admin user already exists.';
END
GO

