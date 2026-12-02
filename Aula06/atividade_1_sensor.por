programa {
  funcao inicio() 
  {
    cadeia sensorruan
    real celsius, fahrenheit

    escreva("sensorruan: ")
    leia(sensorruan)
    escreva("temperatura em celsius: ")
    leia(celsius)
    fahrenheit = (celsius * 9.0 / 5.0 + 32.0)
    escreva(sensorruan, ": ", fahrenheit, "F\n")

    
  }
}
