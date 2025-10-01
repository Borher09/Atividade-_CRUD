CREATE DATABASE IF NOT EXISTS dadosEmpresa_db;
USE dadosEmpresa_db;

CREATE TABLE empresa (
    id INT PRIMARY KEY AUTO_INCREMENT,
    razaoSocial VARCHAR(150) NOT NULL,
    nomeFantasia VARCHAR(150) NOT NULL,
    cnpj CHAR(14) NOT NULL UNIQUE,
    inscricaoEstadual VARCHAR(20),
    telefone VARCHAR(20) NOT NULL,
    email VARCHAR(80) NOT NULL UNIQUE,
    cidade VARCHAR(80) NOT NULL,
    estado CHAR(2) NOT NULL,
    cep CHAR(8) NOT NULL,
    dataCadastro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Inserindo dados de teste
INSERT INTO empresa 
(razaoSocial, nomeFantasia, cnpj, inscricaoEstadual, telefone, email, cidade, estado, cep)
VALUES
('Empresa de Tecnologia LTDA', 'Tech Solutions', '12345678000190', '12345678', '(69)3222-1111', 'contato@techsolutions.com', 'Porto Velho', 'RO', '76820000'),

('Comércio de Alimentos ME', 'Bom Sabor', '98765432000155', '87654321', '(69)3233-2222', 'vendas@bomsabor.com', 'Ji-Paraná', 'RO', '76900000'),

('Construtora Brasil SA', 'Brasil Constrói', '11122233000144', '11223344', '(69)3244-3333', 'contato@brasilconstroi.com', 'Ariquemes', 'RO', '76870000');

-- Verificando dados
SELECT * FROM empresa;

