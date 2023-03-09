terraform {
  required_providers {
    docker = { 
      source = "kreuzwerker/docker"
    }   
  }
}

provider "docker" {
  #host = "tcp://localhost:2375/"
}

resource "docker_container" "owasp_juice_shop" {
  name  = "owasp-juice-shop"
  image = "bkimminich/juice-shop"

  ports {
    internal = 3000
    external = 3000
  }

  restart = "unless-stopped"
}
