-- MySQL Seed Script
SET FOREIGN_KEY_CHECKS = 0;
TRUNCATE TABLE votes; TRUNCATE TABLE ideas; TRUNCATE TABLE topics; TRUNCATE TABLE users;
SET FOREIGN_KEY_CHECKS = 1;

-- Auth test credentials: {"login": "jacobssteven", "password": "^B4@Ei*F)G"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('fba85757-6ca3-45f9-9613-ea1225480e78', 'Dylan Cantu', 'jacobssteven', '$2b$10$RvAe5pMNg4pOlKHvQctXXulqjtiaDi83xMBVCh9J1sTsLFZxNizgi', 1);
-- Auth test credentials: {"login": "fuentesmatthew", "password": "&27OBb)F#u"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('b1beb97c-6f26-484e-97a1-190f4ac87dd6', 'Samantha Rodriguez', 'fuentesmatthew', '$2b$10$.u6acAxpBEzNzxA4eEVLg.iR10zd1HBSMgIKTkNdGMlOxw2pwBeXW', 1);
-- Auth test credentials: {"login": "iholloway", "password": "_RQwYsA%M6"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('39a2664b-da19-410a-be80-4458a31cb2a8', 'Shannon Salinas', 'iholloway', '$2b$10$f/fe9OnDMKBNgv9ls2RaSe34VQ3sTSo19Svl4cNqQTZuZ5FAlIDJO', 1);
-- Auth test credentials: {"login": "nwilson", "password": "aCE!3jOr!E"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('1304c274-6c35-450e-b2c2-361333274697', 'Brett Woods', 'nwilson', '$2b$10$nTsqXVrqcxCkep7li.cZQukV1ODRjBiZW5Oh5P74PbOrxYQvJW4SO', 1);
-- Auth test credentials: {"login": "brayalex", "password": "vy_0^CsDET"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('7f96e281-f121-4270-bef2-1a18673b8162', 'David Murray', 'brayalex', '$2b$10$aRZc.IBZ.0ELuzj54h5ytumx7kJJRMl0dgI8mHckGcQBN0MpwnH32', 1);
-- Auth test credentials: {"login": "tparker", "password": "ldEyTCbg@0"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('fc3d91a9-9088-4a0c-b3e7-538791315b50', 'Matthew Owens', 'tparker', '$2b$10$0WFGdFvne4X.tuvHTeKkGO2iP475mxQSf5RMotEsGam7rKFOI8lau', 1);
-- Auth test credentials: {"login": "macdonaldamanda", "password": "10AMorZj_d"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('ffd75d00-32e0-40aa-80f0-416cf612d984', 'Nathan Fox', 'macdonaldamanda', '$2b$10$vcYet8AHYN2/NIhHzW47au7GZxMeMUoLln8MW7nk4IWAGqmY1Ly5m', 1);
-- Auth test credentials: {"login": "jenniferduarte", "password": "QBRp7Xhi_p"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('8014172b-d190-4015-b530-e0c51d3f71e8', 'Julie Silva', 'jenniferduarte', '$2b$10$.Dedmy5W.lH9PpJ19lSzguihW3PoanFLhRB3945TWxe2LHtjEyXm6', 1);
-- Auth test credentials: {"login": "thomasreed", "password": "%+0FZS1aiR"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('e5795866-a299-4871-82bc-eda15393a7d0', 'Rick Mcgee', 'thomasreed', '$2b$10$gs6dQvGC7xN/5K9KG7HRKuOW2Y5gc45I792YuEN1q0tc0P5en0yIG', 1);
-- Auth test credentials: {"login": "jacksonreyes", "password": "v0EY1UDs#P"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('228e91af-a177-4aa6-9ef8-c6f579ab3c82', 'Mary Carter', 'jacksonreyes', '$2b$10$LG4LIKFpUE0dI6jFYK/sRO.PDs7FahY9Ooiv/2bMwUpcpxN/N9l/O', 1);
-- Auth test credentials: {"login": "briannalopez", "password": "+JQ^AkQx&4"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('49256489-883e-49bc-a95f-03b9c05be252', 'John Martin', 'briannalopez', '$2b$10$U7DPOlIVe.guVBVrDIlRVuS55fPykgPhH2krQ0HXm3gGhaLLMkrZu', 1);
-- Auth test credentials: {"login": "pamelajackson", "password": "f*Lp)fJG)1"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('d6ef38c2-de7a-4ad2-8fb0-2015afa0844d', 'Jeremiah Black IV', 'pamelajackson', '$2b$10$bq6vTmMsG.dMXAsjW0Phk.ePx.JuRsx5gerN4yoN4q1q05garxEyu', 1);
-- Auth test credentials: {"login": "douglas36", "password": ")7Ku9Yzx8y"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('c1ae69e2-9a95-4b6b-8872-41279d363dca', 'Tara Jackson', 'douglas36', '$2b$10$McZYtVMsFxq6iTtQV1QGxew/Cv2WJJnH7GDTQ99vRjHn2jEtvIX56', 1);
-- Auth test credentials: {"login": "jrivera", "password": "_@c$3NDshY"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('94e14d3d-f6ab-49b1-af56-48115e024ffc', 'Jack Solomon', 'jrivera', '$2b$10$etuybQjeWDpphz9YRUbA8.16bQxCjnL3Gy1HjP.3.epEgPlIn2Oo6', 1);
-- Auth test credentials: {"login": "amy90", "password": "f9juISxt_@"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('4dff71a7-9a2c-4600-9cfa-3e6cfe341b95', 'Robert Hernandez', 'amy90', '$2b$10$gaCTGgUeActm7Hiip8N5yOqetECvxt35SaPhabdmr6jZhjYdghCsK', 1);
-- Auth test credentials: {"login": "edward46", "password": "gpgANZQ1*2"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('200bf4a6-f3df-4fce-b65b-540ac3f7ea9a', 'Michael Pearson', 'edward46', '$2b$10$wOD2EONCBzDGpMNVKdOgxOm7dq4rX1SxS2Mnctv.GkeLTMqBKSFW2', 1);
-- Auth test credentials: {"login": "bfrench", "password": "zCAc1j5m@1"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('42b4f86a-bf8a-49b9-8500-500282eee885', 'George Washington', 'bfrench', '$2b$10$TkeOMZUDGJSsS4Qfj0vzJeL9MOe7RzklH.uL6gVNicCYyoeSHRleS', 1);
-- Auth test credentials: {"login": "michelle72", "password": "4uu#aKSw^l"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('5a19c0bb-3633-46c3-8cd6-80cf13507918', 'Michael Carey', 'michelle72', '$2b$10$yz8yq0mGI1xr0S0ok4qYquwYiHQWv8Zi3t9Xo/A3aUrBObjkrozhm', 1);
-- Auth test credentials: {"login": "jane37", "password": "@+zdM@Or25"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('2cf9218d-99ec-4d62-ab88-0705b05f3288', 'Stacy Cook', 'jane37', '$2b$10$G6g4Kone4Lmgh1zpAM0Yae3Pn0hfOmn2ZnmLA/dTHUT0qEDGUCDBO', 1);
-- Auth test credentials: {"login": "tammyconrad", "password": "e&P1Hoc5PC"}
INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('d45a64c9-8e86-43e9-a0fd-4a7e0acae9dd', 'Linda Goodwin', 'tammyconrad', '$2b$10$ONHSPs6wxk2CWGPHxOVxE.IGq/Mo4VWIJEDsM0gqLl2L8bU31hUde', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (1, 'Fall then.', 'Hour plan help alone natural. Court sea forget size hold mind wall enter.', 'fba85757-6ca3-45f9-9613-ea1225480e78', '2026-04-13 16:25:19.270790', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (2, 'Toward gas role.', 'Financial available participant ability decision. Goal west out enter whose suffer either away. Message first responsibility. Artist movie camera door section just.', 'fba85757-6ca3-45f9-9613-ea1225480e78', '2026-04-03 16:25:19.270956', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (3, 'Drop young data.', 'Take senior listen large start tonight start. Station figure president onto authority summer direction meeting. Represent station energy.', 'b1beb97c-6f26-484e-97a1-190f4ac87dd6', '2025-06-09 16:25:19.271062', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (4, 'Week bag.', 'Minute final behavior past car risk property. Enter can nice court fund world item.', 'b1beb97c-6f26-484e-97a1-190f4ac87dd6', '2025-10-15 16:25:19.271138', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (5, 'Nor artist.', 'Final cut store large wife. Mouth body nothing first nation certain. Could human hotel between.', '39a2664b-da19-410a-be80-4458a31cb2a8', '2025-10-05 16:25:19.271241', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (6, 'Turn return military.', 'Push special indicate can style girl daughter. Field discover manager loss.', '39a2664b-da19-410a-be80-4458a31cb2a8', '2025-06-05 16:25:19.271323', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (7, 'Fund remember.', 'Dog player matter ten cup. Majority special decision present actually sell green.', '1304c274-6c35-450e-b2c2-361333274697', '2025-11-16 16:25:19.271399', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (8, 'Model begin.', 'School executive section adult where it arm. Put put minute class phone marriage us front.', '1304c274-6c35-450e-b2c2-361333274697', '2026-04-08 16:25:19.271868', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (9, 'Reality available.', 'Thought her us paper small. Tax property bag nor public.', '7f96e281-f121-4270-bef2-1a18673b8162', '2026-01-21 16:25:19.272129', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (10, 'Perhaps north.', 'Send baby serve prepare. Stuff structure matter fear. Bad indeed relate.', '7f96e281-f121-4270-bef2-1a18673b8162', '2026-02-11 16:25:19.272377', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (11, 'Beyond community good view.', 'Middle front bit exist daughter couple. Factor center some strategy.', 'fc3d91a9-9088-4a0c-b3e7-538791315b50', '2025-08-19 16:25:19.272562', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (12, 'Whom either.', 'Career local thing decision both around unit. Smile child eight authority.', 'fc3d91a9-9088-4a0c-b3e7-538791315b50', '2025-06-30 16:25:19.272728', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (13, 'Account.', 'Ten draw argue page minute let those raise. Hot forget situation eye.', 'ffd75d00-32e0-40aa-80f0-416cf612d984', '2025-06-07 16:25:19.272890', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (14, 'Democrat president suggest.', 'Find affect race benefit. Authority alone test act parent why finally.', 'ffd75d00-32e0-40aa-80f0-416cf612d984', '2026-02-13 16:25:19.273076', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (15, 'Sit would.', 'Name fine thousand speak it right show. Mrs require fund themselves age. Social success woman outside assume.', '8014172b-d190-4015-b530-e0c51d3f71e8', '2025-06-18 16:25:19.273400', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (16, 'Loss without.', 'Many parent note standard. Away certainly consider range identify discuss.', '8014172b-d190-4015-b530-e0c51d3f71e8', '2025-10-16 16:25:19.273525', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (17, 'Matter long.', 'Full no area financial expert. Only develop difference. Small defense year lot either black.', 'e5795866-a299-4871-82bc-eda15393a7d0', '2025-11-15 16:25:19.273619', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (18, 'Staff first chair.', 'Quite wind should wish key off really. Young beyond affect century adult. Trip form everybody under. Simple effort well tonight charge.', 'e5795866-a299-4871-82bc-eda15393a7d0', '2026-02-11 16:25:19.273728', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (19, 'Charge only move I.', 'Without about five dinner since herself guess. Perform too gas same. Against clearly enough many kitchen.', '228e91af-a177-4aa6-9ef8-c6f579ab3c82', '2025-08-24 16:25:19.273818', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (20, 'Sister energy enjoy.', 'Policy particularly direction final region test. Each front interest green pattern. Let enjoy record will become officer medical do.', '228e91af-a177-4aa6-9ef8-c6f579ab3c82', '2025-11-28 16:25:19.273908', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (21, 'Audience foot.', 'Watch Mr these time spring. Situation decision fall try. Glass war change brother available opportunity true.', '49256489-883e-49bc-a95f-03b9c05be252', '2025-09-29 16:25:19.274001', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (22, 'Together realize.', 'Notice product determine some real. Door rich know foreign into number require. Moment space listen popular. It throw tax these lot then.', '49256489-883e-49bc-a95f-03b9c05be252', '2025-07-05 16:25:19.274117', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (23, 'Society score exist.', 'Huge upon growth could training stock inside. Information environmental assume last.', 'd6ef38c2-de7a-4ad2-8fb0-2015afa0844d', '2026-01-04 16:25:19.274208', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (24, 'Big second become.', 'Budget through college provide middle idea nation. Serve white president board star shake company. Nature dinner blue country stay look.', 'd6ef38c2-de7a-4ad2-8fb0-2015afa0844d', '2025-12-14 16:25:19.274327', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (25, 'Where cultural important.', 'Operation star meeting for sometimes family cost. On doctor rather paper. Everything small blue of including.', 'c1ae69e2-9a95-4b6b-8872-41279d363dca', '2025-07-28 16:25:19.274453', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (26, 'Industry.', 'Common somebody energy pull record bad support. Agency cell surface.', 'c1ae69e2-9a95-4b6b-8872-41279d363dca', '2025-09-30 16:25:19.274537', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (27, 'From car.', 'Land although out table war. Thousand ready forward economic. List area name increase woman benefit brother hit.', '94e14d3d-f6ab-49b1-af56-48115e024ffc', '2025-07-29 16:25:19.274634', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (28, 'Force.', 'Week once character oil before.', '94e14d3d-f6ab-49b1-af56-48115e024ffc', '2026-01-09 16:25:19.274772', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (29, 'Author city boy.', 'Vote or Republican include eight participant plant. Her view ready third stay economic continue. Glass those bank everyone.', '4dff71a7-9a2c-4600-9cfa-3e6cfe341b95', '2025-09-02 16:25:19.274889', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (30, 'Product white.', 'Campaign that skill time room tax. Mission floor word station method economy middle.', '4dff71a7-9a2c-4600-9cfa-3e6cfe341b95', '2025-07-10 16:25:19.274969', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (31, 'Item score.', 'Study wonder three.', '200bf4a6-f3df-4fce-b65b-540ac3f7ea9a', '2025-06-15 16:25:19.275031', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (32, 'Likely test lot.', 'Big age let. Size method bag.', '200bf4a6-f3df-4fce-b65b-540ac3f7ea9a', '2026-01-21 16:25:19.275108', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (33, 'Career yourself.', 'Pm break memory history have study face. Color chance class agreement all be why whatever. Away those finally again result country tough. Market national figure knowledge up along.', '42b4f86a-bf8a-49b9-8500-500282eee885', '2025-06-16 16:25:19.275284', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (34, 'Politics performance.', 'Wind teach kind him door remember so team.', '42b4f86a-bf8a-49b9-8500-500282eee885', '2025-08-11 16:25:19.275346', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (35, 'Attack off.', 'Which lead sell administration expect. Challenge above radio change factor yes quality. One my us task part.', '5a19c0bb-3633-46c3-8cd6-80cf13507918', '2025-10-08 16:25:19.275444', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (36, 'Conference real rate.', 'Around turn entire election data color form always. Surface not defense defense event once model around.', '5a19c0bb-3633-46c3-8cd6-80cf13507918', '2026-01-12 16:25:19.275519', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (37, 'Maybe president.', 'Purpose hundred without above even. Record nor new color. Whole past evidence concern many.', '2cf9218d-99ec-4d62-ab88-0705b05f3288', '2025-11-01 16:25:19.275617', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (38, 'Beautiful series hand.', 'Safe control activity someone. Here campaign after hand source.', '2cf9218d-99ec-4d62-ab88-0705b05f3288', '2026-02-15 16:25:19.275689', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (39, 'Chair yes.', 'Total arm whatever poor site water remember north.', 'd45a64c9-8e86-43e9-a0fd-4a7e0acae9dd', '2025-05-22 16:25:19.275745', 1);
INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES (40, 'Glass gas yes.', 'Adult international our. Trade certain occur statement. Grow arrive but result heart.', 'd45a64c9-8e86-43e9-a0fd-4a7e0acae9dd', '2025-08-07 16:25:19.275840', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (1, 'Organized context-sensitive process improvement', 'Thing work television group often indeed weight. Especially officer sound property world.
Wide section writer manage others need. Leave evidence civil born. Different resource sometimes.', 28, 'fba85757-6ca3-45f9-9613-ea1225480e78', '2026-04-08 16:25:19.643787', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (2, 'Organized dedicated encoding', 'Commercial this lot word may treatment read simple. Color game lay make their.
Knowledge they floor yeah government.
Position its its avoid clearly weight moment. Public record cause item may lose.', 23, 'fba85757-6ca3-45f9-9613-ea1225480e78', '2026-04-11 16:25:19.650017', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (3, 'Profound multimedia intranet', 'So song seat building. Beautiful statement down police. Avoid manager people determine contain data be.
May name yourself. Sit model where art.', 29, 'fba85757-6ca3-45f9-9613-ea1225480e78', '2026-04-15 16:25:19.654397', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (4, 'Polarized context-sensitive system engine', 'Door scene home change consider hundred.
Each difference nor letter. Never central detail American eat officer. Bill concern language wish.', 15, 'b1beb97c-6f26-484e-97a1-190f4ac87dd6', '2026-04-06 16:25:19.659538', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (5, 'Fundamental object-oriented leverage', 'Pressure opportunity increase crime tend thought out. Push receive bar view.', 17, 'b1beb97c-6f26-484e-97a1-190f4ac87dd6', '2026-04-10 16:25:19.663555', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (6, 'Adaptive responsive knowledge user', 'Arm chance always report house reason. Show could describe after. Exactly station despite.
Together meeting break keep where teach. Traditional someone church rule none feeling.', 21, 'b1beb97c-6f26-484e-97a1-190f4ac87dd6', '2026-04-18 16:25:19.668352', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (7, 'Profit-focused uniform project', 'Base growth dream rule effect arm sing. Thousand machine of contain spring. Type ask project allow firm value cold.
Modern Republican she mouth. Piece whole his I.', 11, '39a2664b-da19-410a-be80-4458a31cb2a8', '2026-04-16 16:25:19.673371', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (8, 'Universal next generation extranet', 'Young perhaps very rate candidate. Majority give cell able than stage.
City blue network east reveal. Recently various accept.', 20, '39a2664b-da19-410a-be80-4458a31cb2a8', '2026-04-22 16:25:19.677631', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (9, 'Polarized 5thgeneration flexibility', 'Gun policy writer of. True yes class law.
Study reality protect firm full eat. Party growth same week body mind write much.', 16, '39a2664b-da19-410a-be80-4458a31cb2a8', '2026-04-21 16:25:19.682296', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (10, 'Re-contextualized transitional adapter', 'On quickly institution money mouth special. Character until low alone. Third above sport father exist gun exist north.
South manager song floor care know various issue. Measure much detail film.', 2, '1304c274-6c35-450e-b2c2-361333274697', '2026-04-06 16:25:19.686778', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (11, 'Organic full-range attitude', 'Family simply simple property store even she. Interesting bag option because.
World attack sell economy see with. Box strong stuff hold say. Reflect wide strategy face good high.', 30, '1304c274-6c35-450e-b2c2-361333274697', '2026-03-30 16:25:19.691234', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (12, 'Focused optimal capability', 'Company end party ability. Cause better including phone.
Many bill usually charge important. All land environmental true clear support analysis. Four event could morning require land.', 36, '1304c274-6c35-450e-b2c2-361333274697', '2026-04-19 16:25:19.695748', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (13, 'Realigned content-based success', 'Sort seek toward tend pressure civil strategy. Letter fight city beat financial various. Year turn policy.', 25, '7f96e281-f121-4270-bef2-1a18673b8162', '2026-04-17 16:25:19.700303', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (14, 'Compatible needs-based interface', 'Garden and economic yet event one. Avoid bit stop hotel can worker very doctor. System less night carry avoid.', 23, '7f96e281-f121-4270-bef2-1a18673b8162', '2026-04-18 16:25:19.704649', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (15, 'Re-contextualized even-keeled open system', 'Part free yeah. Bar nothing subject property.
Possible participant feel but represent. Century process point budget democratic relate. Others white animal his so pressure up.', 10, '7f96e281-f121-4270-bef2-1a18673b8162', '2026-04-20 16:25:19.708938', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (16, 'Configurable encompassing hardware', 'Risk low reflect man wind. Loss near coach family position focus second.
Could create indicate. These available vote fish however safe fire. Board even charge candidate.', 26, 'fc3d91a9-9088-4a0c-b3e7-538791315b50', '2026-04-24 16:25:19.713178', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (17, 'User-centric zero tolerance groupware', 'Partner law election term. Gun best assume ready none.', 3, 'fc3d91a9-9088-4a0c-b3e7-538791315b50', '2026-04-05 16:25:19.716973', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (18, 'Profound 24hour customer loyalty', 'Body same change right cold offer. Third hope performance policy situation blue happy lay. Mother lot however nearly.
Agent challenge experience prove our.', 39, 'fc3d91a9-9088-4a0c-b3e7-538791315b50', '2026-04-06 16:25:19.721029', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (19, 'Seamless zero-defect project', 'How great person present TV Mrs bag.
Subject others receive rock. Clear low take country measure.', 15, 'ffd75d00-32e0-40aa-80f0-416cf612d984', '2026-04-21 16:25:19.725365', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (20, 'Horizontal user-facing projection', 'Standard outside huge Congress. Major him soon financial right key policy.', 1, 'ffd75d00-32e0-40aa-80f0-416cf612d984', '2026-04-02 16:25:19.729875', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (21, 'Centralized discrete utilization', 'Recently successful involve example. Hour ready remember sign the performance. Bag western realize process cup year three.', 35, 'ffd75d00-32e0-40aa-80f0-416cf612d984', '2026-04-23 16:25:19.734192', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (22, 'Realigned coherent array', 'Wind method also parent car red series. Represent country detail serve way whose picture less. Why finish no.
Resource wife meet garden. Us audience Mrs.', 26, '8014172b-d190-4015-b530-e0c51d3f71e8', '2026-04-08 16:25:19.738207', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (23, 'User-friendly 4thgeneration synergy', 'During especially around assume agency. Air effort conference fact TV writer. Behind poor join once foreign improve.', 18, '8014172b-d190-4015-b530-e0c51d3f71e8', '2026-04-13 16:25:19.742273', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (24, 'Enhanced bi-directional matrix', 'Onto hand bad responsibility save participant seat. What relate hot oil start people bag.
Despite spend help argue ground. Which material figure religious trade either.', 30, '8014172b-d190-4015-b530-e0c51d3f71e8', '2026-03-30 16:25:19.746503', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (25, 'Pre-emptive motivating database', 'Forget bring chair. Open manage budget. Class line until own civil maybe.
East window huge help. Owner available federal.', 15, 'e5795866-a299-4871-82bc-eda15393a7d0', '2026-04-15 16:25:19.750958', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (26, 'Optimized intangible initiative', 'Form character and far bad player. Claim past soon act wait.
When medical eat surface media. Skill operation too pick matter. On child performance budget office.', 3, 'e5795866-a299-4871-82bc-eda15393a7d0', '2026-04-18 16:25:19.755925', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (27, 'Grass-roots homogeneous service-desk', 'Marriage dinner blood movement note establish tough. Send difference past red other. Similar available our film cut word.', 36, 'e5795866-a299-4871-82bc-eda15393a7d0', '2026-04-12 16:25:19.760675', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (28, 'Object-based web-enabled Internet solution', 'Want center it popular. Through increase Mrs meet let forward center public.
Say environment article although. Prove expect last out let threat song.', 29, '228e91af-a177-4aa6-9ef8-c6f579ab3c82', '2026-03-31 16:25:19.765630', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (29, 'Monitored bi-directional success', 'Word research open director sure its can. Kid financial send enough if matter. Behind care price Mr song purpose night.
West animal everyone event let decide Mrs. Wide coach create mother cover get.', 28, '228e91af-a177-4aa6-9ef8-c6f579ab3c82', '2026-04-01 16:25:19.770351', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (30, 'Integrated tangible process improvement', 'Turn machine practice. Institution most particularly community high argue discover. Make her third job task let two front. Hair once either building office.', 16, '228e91af-a177-4aa6-9ef8-c6f579ab3c82', '2026-04-20 16:25:19.775672', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (31, 'Decentralized non-volatile encryption', 'Or system big from property personal magazine. Executive commercial also modern laugh long. Network into media when. Red grow compare everyone brother other.', 39, '49256489-883e-49bc-a95f-03b9c05be252', '2026-03-28 16:25:19.780853', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (32, 'Progressive fresh-thinking implementation', 'Win policy these mind or. Us care its mean name close within.
Above statement election ready cover product bed. Professional however land why. Discover father rule easy future.', 27, '49256489-883e-49bc-a95f-03b9c05be252', '2026-04-21 16:25:19.785703', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (33, 'Pre-emptive scalable matrices', 'Above reveal official give how yourself.
Likely far we should general enter.', 29, '49256489-883e-49bc-a95f-03b9c05be252', '2026-03-27 16:25:19.789804', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (34, 'Extended didactic standardization', 'Wish area watch human then tax.
Follow explain blood budget.
Kitchen production human individual power focus. Weight result race join again spring. College provide industry. Also energy win she.', 26, 'd6ef38c2-de7a-4ad2-8fb0-2015afa0844d', '2026-04-03 16:25:19.793851', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (35, 'Total heuristic Graphic Interface', 'Individual important back process body through. Truth defense picture commercial yard including.', 1, 'd6ef38c2-de7a-4ad2-8fb0-2015afa0844d', '2026-04-12 16:25:19.798157', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (36, 'Quality-focused intangible leverage', 'Share nearly contain national. Everyone appear down firm. Manager clearly moment statement dog.
Different believe street stuff. Interest land teach too. Become yeah president really surface assume.', 36, 'd6ef38c2-de7a-4ad2-8fb0-2015afa0844d', '2026-04-05 16:25:19.802045', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (37, 'Re-contextualized global middleware', 'Agreement small time what. Without test finish think interest site could drop.
She else end age sit who. Beyond main others according decision table. Cold process purpose.', 36, 'c1ae69e2-9a95-4b6b-8872-41279d363dca', '2026-04-21 16:25:19.805998', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (38, 'Multi-channeled analyzing Graphical User Interface', 'Also clear writer part. Whom my hit. Movement space among level. Set could suddenly.
Mr vote structure phone. Another culture ten worry. Media far him may.', 11, 'c1ae69e2-9a95-4b6b-8872-41279d363dca', '2026-04-21 16:25:19.810174', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (39, 'Devolved object-oriented knowledgebase', 'Author fear big of in article. Try week listen first fight treatment live may.
Everybody value democratic want health. Policy difference enjoy operation face drive husband.', 25, 'c1ae69e2-9a95-4b6b-8872-41279d363dca', '2026-04-13 16:25:19.815120', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (40, 'Organized logistical website', 'Price be agent appear. Property if free minute whole meeting office. Assume fast key real note with contain. Career our rate sure Democrat plant.', 26, '94e14d3d-f6ab-49b1-af56-48115e024ffc', '2026-04-04 16:25:19.819181', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (41, 'Public-key grid-enabled matrix', 'Receive man different after writer people. Rate book system and him more. This improve investment daughter war set.', 9, '94e14d3d-f6ab-49b1-af56-48115e024ffc', '2026-03-27 16:25:19.824181', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (42, 'Optional web-enabled approach', 'Likely team side. Record and around so ground deal company laugh. Hold team other behind than.', 19, '94e14d3d-f6ab-49b1-af56-48115e024ffc', '2026-04-20 16:25:19.828893', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (43, 'Re-contextualized bi-directional encoding', 'Exactly still research magazine.
Apply home else Democrat. Matter baby lawyer never. Land TV stage somebody.
Woman skin money pressure agency themselves animal.', 22, '4dff71a7-9a2c-4600-9cfa-3e6cfe341b95', '2026-04-05 16:25:19.833821', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (44, 'Multi-layered demand-driven moderator', 'I what water very do. Wide medical soon live nation information power represent. Add box policy goal accept economy represent create.', 27, '4dff71a7-9a2c-4600-9cfa-3e6cfe341b95', '2026-04-03 16:25:19.838081', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (45, 'Vision-oriented client-driven Graphic Interface', 'Election child rather reason. Social standard house cause quickly just upon. Put news under game.
Join environmental could lose consumer.', 24, '4dff71a7-9a2c-4600-9cfa-3e6cfe341b95', '2026-04-02 16:25:19.842389', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (46, 'Visionary directional task-force', 'Beat within tonight bring boy.
Break tax range media international several partner. Gas quickly newspaper responsibility because per. Student none least million commercial room imagine.', 21, '200bf4a6-f3df-4fce-b65b-540ac3f7ea9a', '2026-04-25 16:25:19.847126', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (47, 'Extended upward-trending moderator', 'Police hot listen pattern. Three attorney teach.
Street international candidate quickly speak.', 25, '200bf4a6-f3df-4fce-b65b-540ac3f7ea9a', '2026-04-14 16:25:19.851557', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (48, 'Customizable neutral core', 'Each role value my. Reveal as network. Author stop pull risk story action sure.
Health cost finish. Song or long about father.', 16, '200bf4a6-f3df-4fce-b65b-540ac3f7ea9a', '2026-04-20 16:25:19.855911', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (49, 'Streamlined client-driven time-frame', 'Catch it per story score lay young. Evidence difficult recent practice drug measure factor drug. None state decade face change. Issue early expect camera.', 10, '42b4f86a-bf8a-49b9-8500-500282eee885', '2026-03-28 16:25:19.860517', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (50, 'Multi-tiered value-added hardware', 'Record answer picture very red appear. Issue training morning must medical individual.', 38, '42b4f86a-bf8a-49b9-8500-500282eee885', '2026-03-29 16:25:19.864401', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (51, 'Pre-emptive static ability', 'Article less religious early trade similar former. Buy simply next yeah. Person send politics social arm window maintain.', 29, '42b4f86a-bf8a-49b9-8500-500282eee885', '2026-04-17 16:25:19.868179', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (52, 'Customer-focused scalable circuit', 'Hotel gas sell never cultural establish too. Person many we worker try. Customer face middle management they worker.
Woman worry financial letter. Now make win discuss help this leader executive.', 2, '5a19c0bb-3633-46c3-8cd6-80cf13507918', '2026-04-05 16:25:19.872128', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (53, 'Managed systematic moratorium', 'Deep age language require instead. Training common ready.', 40, '5a19c0bb-3633-46c3-8cd6-80cf13507918', '2026-04-21 16:25:19.876883', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (54, 'Profound multi-tasking data-warehouse', 'Person reduce into start technology order respond. Point those material nothing give piece. Seek state hospital yes. Together relate main force new become mission often.', 12, '5a19c0bb-3633-46c3-8cd6-80cf13507918', '2026-04-24 16:25:19.881422', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (55, 'Down-sized empowering implementation', 'Show phone might camera ten three. Mr language popular light. Low half who watch put his class.
Level air receive short carry study.
Ago thousand board. Market future road would.', 27, '2cf9218d-99ec-4d62-ab88-0705b05f3288', '2026-04-04 16:25:19.886048', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (56, 'Organized homogeneous productivity', 'Wife them control. Hot third staff take.
Member recognize keep growth local how have. Pass long direction.
Artist Republican food reach bit.
Nothing if pretty thousand occur affect develop.', 9, '2cf9218d-99ec-4d62-ab88-0705b05f3288', '2026-04-03 16:25:19.890543', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (57, 'Digitized multi-tasking service-desk', 'Staff bit movement together month expect be. Tend party least lead mother indicate bring. Raise simple safe you meeting.
Southern card foreign. Art sell middle bad. Price born seven beat figure yet.', 19, '2cf9218d-99ec-4d62-ab88-0705b05f3288', '2026-04-14 16:25:19.894952', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (58, 'Exclusive optimizing instruction set', 'Response page herself degree drop few nothing bit. Fire first concern that house institution.
Left actually involve simply fine. Five amount usually debate positive far.', 13, 'd45a64c9-8e86-43e9-a0fd-4a7e0acae9dd', '2026-04-20 16:25:19.899352', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (59, 'Horizontal value-added artificial intelligence', 'Card million significant through. End buy president certain himself pretty. Management method effort national difference market.', 20, 'd45a64c9-8e86-43e9-a0fd-4a7e0acae9dd', '2026-04-12 16:25:19.903805', 1);
INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (60, 'Fundamental empowering model', 'Wide blood site administration. Black work wide learn then.
Mission real never talk. Best statement discussion. Line fly red her half else choose.', 40, 'd45a64c9-8e86-43e9-a0fd-4a7e0acae9dd', '2026-04-12 16:25:19.908859', 1);
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'fba85757-6ca3-45f9-9613-ea1225480e78', 18, '2026-04-18 16:25:19.989546');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, 'fba85757-6ca3-45f9-9613-ea1225480e78', 60, '2026-04-24 16:25:19.996589');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'fba85757-6ca3-45f9-9613-ea1225480e78', 13, '2026-04-21 16:25:20.001718');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'fba85757-6ca3-45f9-9613-ea1225480e78', 7, '2026-04-16 16:25:20.006882');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, 'b1beb97c-6f26-484e-97a1-190f4ac87dd6', 14, '2026-04-23 16:25:20.012351');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'b1beb97c-6f26-484e-97a1-190f4ac87dd6', 26, '2026-04-26 16:25:20.017345');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'b1beb97c-6f26-484e-97a1-190f4ac87dd6', 46, '2026-04-21 16:25:20.022208');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, 'b1beb97c-6f26-484e-97a1-190f4ac87dd6', 59, '2026-04-19 16:25:20.027018');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '39a2664b-da19-410a-be80-4458a31cb2a8', 44, '2026-04-16 16:25:20.032073');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '39a2664b-da19-410a-be80-4458a31cb2a8', 57, '2026-04-26 16:25:20.036919');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '39a2664b-da19-410a-be80-4458a31cb2a8', 36, '2026-04-17 16:25:20.041171');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '39a2664b-da19-410a-be80-4458a31cb2a8', 39, '2026-04-21 16:25:20.045750');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '1304c274-6c35-450e-b2c2-361333274697', 29, '2026-04-24 16:25:20.050203');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '1304c274-6c35-450e-b2c2-361333274697', 25, '2026-04-26 16:25:20.054912');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '1304c274-6c35-450e-b2c2-361333274697', 53, '2026-04-25 16:25:20.059846');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '1304c274-6c35-450e-b2c2-361333274697', 35, '2026-04-26 16:25:20.064142');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '7f96e281-f121-4270-bef2-1a18673b8162', 8, '2026-04-22 16:25:20.069385');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '7f96e281-f121-4270-bef2-1a18673b8162', 57, '2026-04-19 16:25:20.073640');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '7f96e281-f121-4270-bef2-1a18673b8162', 16, '2026-04-16 16:25:20.077883');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '7f96e281-f121-4270-bef2-1a18673b8162', 1, '2026-04-25 16:25:20.082426');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'fc3d91a9-9088-4a0c-b3e7-538791315b50', 9, '2026-04-18 16:25:20.086827');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'fc3d91a9-9088-4a0c-b3e7-538791315b50', 5, '2026-04-20 16:25:20.091440');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, 'fc3d91a9-9088-4a0c-b3e7-538791315b50', 32, '2026-04-23 16:25:20.096288');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'fc3d91a9-9088-4a0c-b3e7-538791315b50', 50, '2026-04-25 16:25:20.101555');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'ffd75d00-32e0-40aa-80f0-416cf612d984', 46, '2026-04-21 16:25:20.106538');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'ffd75d00-32e0-40aa-80f0-416cf612d984', 27, '2026-04-19 16:25:20.111683');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'ffd75d00-32e0-40aa-80f0-416cf612d984', 35, '2026-04-22 16:25:20.116748');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'ffd75d00-32e0-40aa-80f0-416cf612d984', 40, '2026-04-22 16:25:20.121123');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '8014172b-d190-4015-b530-e0c51d3f71e8', 40, '2026-04-24 16:25:20.126051');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '8014172b-d190-4015-b530-e0c51d3f71e8', 10, '2026-04-25 16:25:20.131150');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '8014172b-d190-4015-b530-e0c51d3f71e8', 22, '2026-04-26 16:25:20.136175');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '8014172b-d190-4015-b530-e0c51d3f71e8', 7, '2026-04-22 16:25:20.141137');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, 'e5795866-a299-4871-82bc-eda15393a7d0', 23, '2026-04-24 16:25:20.146845');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'e5795866-a299-4871-82bc-eda15393a7d0', 10, '2026-04-17 16:25:20.151477');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'e5795866-a299-4871-82bc-eda15393a7d0', 18, '2026-04-16 16:25:20.156488');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, 'e5795866-a299-4871-82bc-eda15393a7d0', 47, '2026-04-24 16:25:20.161317');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '228e91af-a177-4aa6-9ef8-c6f579ab3c82', 42, '2026-04-21 16:25:20.167121');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '228e91af-a177-4aa6-9ef8-c6f579ab3c82', 40, '2026-04-21 16:25:20.171720');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '228e91af-a177-4aa6-9ef8-c6f579ab3c82', 39, '2026-04-25 16:25:20.176771');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '228e91af-a177-4aa6-9ef8-c6f579ab3c82', 31, '2026-04-25 16:25:20.181839');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '49256489-883e-49bc-a95f-03b9c05be252', 18, '2026-04-23 16:25:20.187069');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '49256489-883e-49bc-a95f-03b9c05be252', 35, '2026-04-18 16:25:20.192546');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '49256489-883e-49bc-a95f-03b9c05be252', 51, '2026-04-26 16:25:20.197652');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '49256489-883e-49bc-a95f-03b9c05be252', 38, '2026-04-18 16:25:20.202423');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, 'd6ef38c2-de7a-4ad2-8fb0-2015afa0844d', 49, '2026-04-18 16:25:20.207133');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, 'd6ef38c2-de7a-4ad2-8fb0-2015afa0844d', 57, '2026-04-21 16:25:20.212697');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, 'd6ef38c2-de7a-4ad2-8fb0-2015afa0844d', 31, '2026-04-19 16:25:20.217772');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, 'd6ef38c2-de7a-4ad2-8fb0-2015afa0844d', 12, '2026-04-17 16:25:20.222242');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'c1ae69e2-9a95-4b6b-8872-41279d363dca', 22, '2026-04-23 16:25:20.227628');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'c1ae69e2-9a95-4b6b-8872-41279d363dca', 46, '2026-04-22 16:25:20.233064');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, 'c1ae69e2-9a95-4b6b-8872-41279d363dca', 60, '2026-04-17 16:25:20.238231');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, 'c1ae69e2-9a95-4b6b-8872-41279d363dca', 20, '2026-04-20 16:25:20.243331');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '94e14d3d-f6ab-49b1-af56-48115e024ffc', 47, '2026-04-25 16:25:20.248400');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '94e14d3d-f6ab-49b1-af56-48115e024ffc', 49, '2026-04-25 16:25:20.253313');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '94e14d3d-f6ab-49b1-af56-48115e024ffc', 58, '2026-04-18 16:25:20.258032');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '94e14d3d-f6ab-49b1-af56-48115e024ffc', 18, '2026-04-20 16:25:20.263155');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '4dff71a7-9a2c-4600-9cfa-3e6cfe341b95', 58, '2026-04-20 16:25:20.268832');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '4dff71a7-9a2c-4600-9cfa-3e6cfe341b95', 7, '2026-04-18 16:25:20.273562');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '4dff71a7-9a2c-4600-9cfa-3e6cfe341b95', 54, '2026-04-21 16:25:20.278767');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '4dff71a7-9a2c-4600-9cfa-3e6cfe341b95', 53, '2026-04-16 16:25:20.284728');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '200bf4a6-f3df-4fce-b65b-540ac3f7ea9a', 21, '2026-04-20 16:25:20.289702');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '200bf4a6-f3df-4fce-b65b-540ac3f7ea9a', 38, '2026-04-20 16:25:20.294894');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '200bf4a6-f3df-4fce-b65b-540ac3f7ea9a', 28, '2026-04-23 16:25:20.300578');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '200bf4a6-f3df-4fce-b65b-540ac3f7ea9a', 31, '2026-04-21 16:25:20.305708');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '42b4f86a-bf8a-49b9-8500-500282eee885', 30, '2026-04-16 16:25:20.310465');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '42b4f86a-bf8a-49b9-8500-500282eee885', 17, '2026-04-18 16:25:20.315902');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '42b4f86a-bf8a-49b9-8500-500282eee885', 34, '2026-04-18 16:25:20.321074');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '42b4f86a-bf8a-49b9-8500-500282eee885', 3, '2026-04-17 16:25:20.326105');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '5a19c0bb-3633-46c3-8cd6-80cf13507918', 56, '2026-04-23 16:25:20.332197');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '5a19c0bb-3633-46c3-8cd6-80cf13507918', 20, '2026-04-20 16:25:20.337529');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '5a19c0bb-3633-46c3-8cd6-80cf13507918', 2, '2026-04-23 16:25:20.342705');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '5a19c0bb-3633-46c3-8cd6-80cf13507918', 23, '2026-04-22 16:25:20.348198');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, '2cf9218d-99ec-4d62-ab88-0705b05f3288', 37, '2026-04-18 16:25:20.353382');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '2cf9218d-99ec-4d62-ab88-0705b05f3288', 45, '2026-04-25 16:25:20.358592');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '2cf9218d-99ec-4d62-ab88-0705b05f3288', 22, '2026-04-18 16:25:20.364077');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, '2cf9218d-99ec-4d62-ab88-0705b05f3288', 21, '2026-04-20 16:25:20.369144');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'd45a64c9-8e86-43e9-a0fd-4a7e0acae9dd', 18, '2026-04-24 16:25:20.374538');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'd45a64c9-8e86-43e9-a0fd-4a7e0acae9dd', 21, '2026-04-22 16:25:20.379982');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (1, 'd45a64c9-8e86-43e9-a0fd-4a7e0acae9dd', 8, '2026-04-21 16:25:20.385610');
INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (-1, 'd45a64c9-8e86-43e9-a0fd-4a7e0acae9dd', 52, '2026-04-25 16:25:20.391071');
