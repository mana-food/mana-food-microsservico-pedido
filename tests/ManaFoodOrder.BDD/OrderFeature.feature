Funcionalidade: Gestão de Pedidos
  Como usuário do sistema ManaFood
  Quero gerenciar pedidos
  Para que eu possa criar, atualizar, listar e deletar pedidos

  Cenário: Criar um novo pedido
    Dado que eu tenho um payload de pedido válido
    Quando eu envio uma requisição POST para /api/order
    Então o status da resposta deve ser 201
    E a resposta deve conter os detalhes do pedido

  Cenário: Listar todos os pedidos
    Quando eu envio uma requisição GET para /api/order
    Então o status da resposta deve ser 200
    E a resposta deve conter uma lista de pedidos

  Cenário: Atualizar um pedido
    Dado que existe um id de pedido
    Quando eu envio uma requisição PUT para /api/order/{id}
    Então o status da resposta deve ser 200
    E a resposta deve conter os detalhes do pedido atualizado

  Cenário: Deletar um pedido
    Dado que existe um id de pedido
    Quando eu envio uma requisição DELETE para /api/order/{id}
    Então o status da resposta deve ser 204
