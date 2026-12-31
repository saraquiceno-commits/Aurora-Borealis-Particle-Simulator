# Aurora-Borealis-Particle-Simulator
Simulation of the precipitation of charged particles in the Earth's magnetosphere and their interaction with the atmosphere, with the aim of modeling the aurora borealis.


*Estado*: Fase 1 & 2 Completed.
----
## Table of Contents
- [Preliminary Porject Description](#preliminary-project-description)
- [Physical Principles](#physical-principles)
- [Estructura del Repositorio](#estructura-del-repositorio)
- [Phase 1 — Preliminary simulation in MATLAB](#phase-1--simulation-matlab)
  - [Instalation and ejecution](#instalation-and-ejecution)
  - [function reference](#function-reference)
  - [System parameters](#systemparameters)
- [Phase 2 — GPU & Google Colab (Roadmap)](#phase-2--gpu--google-colab-roadmap)
- [Phase 3 — Interaction with Atmospheric Gases (Roadmap)](#fase-3--interaction-with-atmospheric-gases-roadmap)
- [Visual results](#visual-results)
- [References](#references)
---
This simulator models the dynamics of charged particles (protons and electrons from the solar wind) that travel along the Earth’s dipole magnetic field lines and precipitate into the atmosphere in the polar regions, generating the phenomenon of the northern and southern lights.
El proyecto está estructurado en tres fases:
 
| Phase | Description | Tools | Status |
|------|-------------|------------|--------|
| 1 | Dipole trajectories, atmosphere detection | MATLAB + ODE45 | Completed |
| 2 | Massive simulation of 500,000 particles in parallel| Python + CUDA / Google Colab| In progress |
| 3 | Hypothetical interaction with atmospheric gases (O, N₂, O₂) | Python + módulo colisional | In the last stage |
----
## Physical principles
 
### Dipolar Magnetic Field
 
The Earth's magnetic field can be approximated as a **magnetic dipole**, whose expression in Cartesian coordinates is:
 
$$\vec{B}(\vec{r}) = \frac{M}{r^5} \begin{pmatrix} 3x z \\ 3y z \\ 3z^2 - r^2 \end{pmatrix}$$
 
where:
- $M$ is the magnetic moment of the dipole  (proportional to $\approx 8 \times 10^{22}\ \text{A·m}^2$ for Earth)
- $\vec{r} = (x, y, z)$ is the particle's position
- $r = |\vec{r}|$ is the distance to the center of the dipole

### Lorentz force
 The motion of a charged particle in a magnetic field is regulated by
 
$$m\frac{d\vec{v}}{dt} = q(\vec{v} \times \vec{B})$$
 
This force is perpendicular to the velocity, so it does no work on the particle (kinetic energy is conserved). However, it curves the trajectory, producing the characteristic helical motion around the field lines.

### State System for ODE45
 
The state of each particle is a 6-component vector that is numerically integrated:
 
$$\mathbf{y} = [v_x,\ v_y,\ v_z,\ x,\ y,\ z]^T$$
 
The differential equation to be integrated is:
 
$$\dot{\mathbf{y}} = \begin{bmatrix} \vec{a} = (q/m)(\vec{v} \times \vec{B}) \\ \dot{\vec{r}} = \vec{v} \end{bmatrix}$$

### Magnetic Mirror and Polar Precipitation
Particles trapped in the Van Allen belt experience the magnetic mirror effect, as they approach the poles, where the magnetic field intensifies, the angle of incidence $\alpha$ increases until the parallel velocity component reverses, causing the particle to bounce back. Those that pass through the loss cone plunge into the atmosphere, giving rise to auroras.

## Results (Python simulation)
500,000 particles simulated. 5,129 (about 1%) reached the atmosphere.
Impacts concentrate at about 65 to 68 degrees latitude in both hemispheres.

![Distribution of particle impacts by latitude](histograma_impactos.png)

## Repository structure
- matlab: trajectories with ODE45
- python: parallel simulation with CUDA
- unity: visual prototype
