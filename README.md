# Movimento Básico no Unity

Projeto simples criado para aprender:
- C#
- Unity
- movimentação
- lógica de programação

## O que o projeto faz

O jogador pode:
- mover para esquerda (A)
- mover para frente(W)
- mover para baixo(S)
- mover para direita (D)

O objeto possui:
- Rigidbody
- gravidade
- colisão com o chão

## Tecnologias usadas

- Unity 6
- C#
- Visual Studio Code

## O que aprendi

- if
- Input.GetKey
- transform.Translate
- Rigidbody
- Collider
- eixo X e Y
- organização de código

## Código principal

```csharp
if (Input.GetKey(KeyCode.D))
{
    transform.Translate(velocidade, 0, 0);
}
```

## Próximos passos

- adicionar pulo
- melhorar movimentação
- criar câmera seguindo jogador
