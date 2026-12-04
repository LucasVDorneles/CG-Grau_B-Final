# Computação Gráfica Avançada — Grau B

## Sobre o projeto

Continuação do trabalho prático do Grau A, desenvolvido na Unity 6 com o High Definition Render Pipeline (HDRP). A Cornell Box original foi reaproveitada e adaptada para demonstrar materiais fisicamente baseados (PBR), iluminação HDR e efeitos de pós-processamento em tempo real.

## Implementações do Grau B

- **PBR:** adição de seis esferas para comparar materiais metálicos e dielétricos, variações de rugosidade e o efeito de Fresnel. Utilização de Reflection Probe para auxiliar nas reflexões do ambiente.
- **HDR:** controle de exposição fixa e comparação entre os modos de Tone Mapping None, Neutral e ACES.
- **SSAO:** aproximação da oclusão ambiental em regiões de contato e cantos da cena.
- **Bloom:** simulação do espalhamento óptico da luz a partir de um painel com material emissivo.
- **Depth of Field:** simulação da profundidade de campo e do desfoque da câmera.
- **Chromatic Aberration:** simulação da separação dos canais de cor causada por imperfeições ópticas de lentes.
- **Painel interativo:** interface desenvolvida em C# e UI Toolkit para modificar os efeitos gráficos durante a execução, comparar resultados e restaurar as configurações iniciais.

## Apresentação e resultados

A apresentação demonstra os conceitos implementados e suas contribuições para a aparência da cena. O painel interativo permite comparar os efeitos em tempo real, evidenciando sua aplicação prática no desenvolvimento de jogos digitais.

## Como executar

1. Abra o projeto na Unity 6 com HDRP.
2. Abra a cena correspondente ao Grau B na pasta `Assets`.
3. Pressione **Play** e utilize o painel de configurações gráficas para testar os efeitos.

## Referências e recursos

- [Unity — Documentação oficial](https://docs.unity3d.com/)
- [Unity — High Definition Render Pipeline (HDRP)](https://docs.unity3d.com/Packages/com.unity.render-pipelines.high-definition@17.0/manual/index.html)
- [Unity — UI Toolkit](https://docs.unity3d.com/Manual/UIElements.html)
- Cornell Box, objetos e materiais reaproveitados do Grau A, além das primitivas e materiais HDRP utilizados na própria Unity.
