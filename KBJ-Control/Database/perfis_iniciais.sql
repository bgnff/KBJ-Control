-- Perfis iniciais, preservando usuários e vínculos já existentes.
-- Execute no banco kbj_control após fazer backup e confirmar o usuário administrador.
START TRANSACTION;
INSERT INTO funcoes (nome, descricao)
SELECT 'ADMINISTRADOR', 'Gerencia acessos e dados da portaria'
WHERE NOT EXISTS (SELECT 1 FROM funcoes WHERE nome = 'ADMINISTRADOR');
INSERT INTO funcoes (nome, descricao)
SELECT 'RECEPCIONISTA', 'Opera visitas e consultas da portaria'
WHERE NOT EXISTS (SELECT 1 FROM funcoes WHERE nome = 'RECEPCIONISTA');
INSERT INTO usuarios_funcoes (usuario_id, funcao_id)
SELECT u.usuario_id, (SELECT MIN(funcao_id) FROM funcoes WHERE nome = 'ADMINISTRADOR')
FROM usuarios u WHERE u.nome_usuario = 'bgn' AND u.status_ativo = 'ATIVA'
  AND NOT EXISTS (SELECT 1 FROM usuarios_funcoes uf JOIN funcoes f ON f.funcao_id = uf.funcao_id WHERE uf.usuario_id = u.usuario_id AND f.nome = 'ADMINISTRADOR');
COMMIT;
