-- Grupos de compatibilidade; os códigos são dados demonstrativos, não regras do software.
INSERT INTO CustomizationTypes (Code,Description,CreatedAt) SELECT 'FRIES','Personalização de porções de batatas',strftime('%Y-%m-%d %H:%M:%f','now') WHERE NOT EXISTS (SELECT 1 FROM CustomizationTypes WHERE Code='FRIES');
INSERT INTO CustomizationTypes (Code,Description,CreatedAt) SELECT 'BURGER_BEEF','Personalização de hambúrgueres bovinos',strftime('%Y-%m-%d %H:%M:%f','now') WHERE NOT EXISTS (SELECT 1 FROM CustomizationTypes WHERE Code='BURGER_BEEF');
INSERT INTO CustomizationTypes (Code,Description,CreatedAt) SELECT 'SANDWICH','Personalização de sanduíches',strftime('%Y-%m-%d %H:%M:%f','now') WHERE NOT EXISTS (SELECT 1 FROM CustomizationTypes WHERE Code='SANDWICH');
INSERT INTO CustomizationTypes (Code,Description,CreatedAt) SELECT 'PIZZA','Personalização de pizzas',strftime('%Y-%m-%d %H:%M:%f','now') WHERE NOT EXISTS (SELECT 1 FROM CustomizationTypes WHERE Code='PIZZA');
INSERT INTO CustomizationTypes (Code,Description,CreatedAt) SELECT 'MEAL','Personalização de refeições',strftime('%Y-%m-%d %H:%M:%f','now') WHERE NOT EXISTS (SELECT 1 FROM CustomizationTypes WHERE Code='MEAL');
INSERT INTO CustomizationTypeItems (RestaurantMenuItemId,CustomizationTypeId,CreatedAt)
SELECT i.Id,t.Id,strftime('%Y-%m-%d %H:%M:%f','now')
FROM RestaurantMenuItems i CROSS JOIN CustomizationTypes t
WHERE t.Code='BURGER_BEEF' AND t.DeletedAt IS NULL AND i.DeletedAt IS NULL
AND i.Name IN ('X-Bacon','Hambúrguer bovino','Pão brioche','Queijo','Bacon')
AND NOT EXISTS (SELECT 1 FROM CustomizationTypeItems x WHERE x.RestaurantMenuItemId=i.Id AND x.CustomizationTypeId=t.Id AND x.DeletedAt IS NULL);
INSERT INTO CustomizationTypeItems (RestaurantMenuItemId,CustomizationTypeId,CreatedAt)
SELECT i.Id,t.Id,strftime('%Y-%m-%d %H:%M:%f','now')
FROM RestaurantMenuItems i CROSS JOIN CustomizationTypes t
WHERE t.Code='SANDWICH' AND t.DeletedAt IS NULL AND i.DeletedAt IS NULL
AND i.Name IN ('X-Bacon','Pão brioche','Bacon')
AND NOT EXISTS (SELECT 1 FROM CustomizationTypeItems x WHERE x.RestaurantMenuItemId=i.Id AND x.CustomizationTypeId=t.Id AND x.DeletedAt IS NULL);
INSERT INTO CustomizationTypeItems (RestaurantMenuItemId,CustomizationTypeId,CreatedAt)
SELECT i.Id,t.Id,strftime('%Y-%m-%d %H:%M:%f','now')
FROM RestaurantMenuItems i CROSS JOIN CustomizationTypes t
WHERE t.Code='PIZZA' AND t.DeletedAt IS NULL AND i.DeletedAt IS NULL
AND i.Name IN ('Pizza de calabresa','Massa de pizza','Calabresa','Muçarela','Molho de tomate')
AND NOT EXISTS (SELECT 1 FROM CustomizationTypeItems x WHERE x.RestaurantMenuItemId=i.Id AND x.CustomizationTypeId=t.Id AND x.DeletedAt IS NULL);
INSERT INTO CustomizationTypeItems (RestaurantMenuItemId,CustomizationTypeId,CreatedAt)
SELECT i.Id,t.Id,strftime('%Y-%m-%d %H:%M:%f','now')
FROM RestaurantMenuItems i CROSS JOIN CustomizationTypes t
WHERE t.Code='MEAL' AND t.DeletedAt IS NULL AND i.DeletedAt IS NULL
AND i.Name IN ('Prato feito de frango','Arroz','Frango','Feijão','Salada')
AND NOT EXISTS (SELECT 1 FROM CustomizationTypeItems x WHERE x.RestaurantMenuItemId=i.Id AND x.CustomizationTypeId=t.Id AND x.DeletedAt IS NULL);
INSERT INTO CustomizationTypeItems (RestaurantMenuItemId,CustomizationTypeId,CreatedAt)
SELECT i.Id,t.Id,strftime('%Y-%m-%d %H:%M:%f','now')
FROM RestaurantMenuItems i CROSS JOIN CustomizationTypes t
WHERE t.Code='FRIES' AND t.DeletedAt IS NULL AND i.DeletedAt IS NULL
AND i.Name IN ('Batata frita','Bacon','Queijo')
AND NOT EXISTS (SELECT 1 FROM CustomizationTypeItems x WHERE x.RestaurantMenuItemId=i.Id AND x.CustomizationTypeId=t.Id AND x.DeletedAt IS NULL);
