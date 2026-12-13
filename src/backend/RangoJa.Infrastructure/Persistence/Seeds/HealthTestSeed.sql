INSERT INTO HealthTest (Mensagem)
SELECT 'Banco de dados inicializado com sucesso'
WHERE NOT EXISTS
(
    SELECT 1
    FROM HealthTest
    WHERE Mensagem = 'Banco de dados inicializado com sucesso'
);