-- CRIAR O BANCO DE DADOS
CREATE DATABASE programacao_do_zero;

-- USAR O BANCO DE DADOS
USE programacao_do_zero;

-- CRIAR TABELA USUARIO
CREATE TABLE usuario (
	id INT NOT NULL AUTO_INCREMENT,
	nome VARCHAR(50) NOT NULL,
	sobrenome VARCHAR(150) NOT NULL,
	telefone VARCHAR(15) NOT NULL,
	email VARCHAR(50) NOT NULL,
	genero VARCHAR(20) NOT NULL,
	senha VARCHAR(30) NOT NULL,
	PRIMARY KEY (id)
);

-- CRIAR TABELA ENDERECO
CREATE TABLE endereco (
	id INT NOT NULL AUTO_INCREMENT,
    rua VARCHAR(250) NOT NULL,
    numero VARCHAR(30) NOT NULL,
    bairro VARCHAR(150) NOT NULL,    
    cidade VARCHAR(250) NOT NULL,
    complemento VARCHAR(150) NULL,
    cep VARCHAR(9) NOT NULL,
    estado VARCHAR(2) NOT NULL,
    PRIMARY KEY (id)
);

-- RELACIONAR TABELA ENDERECO
ALTER TABLE endereco ADD usuario_id INT NOT NULL;

-- ADICIONAR CHAVE ESTRANGEIRA
ALTER TABLE endereco
ADD CONSTRAINT FK_usuario FOREIGN KEY (usuario_id)
REFERENCES usuario(id); 

-- INSERIR USUARIOS
INSERT INTO usuario(
nome, sobrenome, telefone, email, genero, senha)
VALUES (
'Fabricio', 'Balani', '67 99256-6216',
'fbalanibarros@gmail.com', 'masculino', 'Senha123');

INSERT INTO usuario(
nome, sobrenome, telefone, email, genero, senha)
VALUES (
'Joao', 'das Couves', '67 99416-6216',
'dascouve@gmail.com', 'masculino', 'Senha456');

-- SELECIONAR TODOS OS USUARIOS
SELECT * FROM usuario;

-- SELECIONAR USUARIO ESPECIFICO
SELECT * FROM usuario WHERE email = 'fbalanibarros@gmail.com';

-- ALTERAR DADOS DO USUARIO
UPDATE usuario SET email = 'dascouvealterado@gmail.com' WHERE id = 2;

-- EXCLUIR USUARIO
DELETE FROM usuario WHERE id = 3;

