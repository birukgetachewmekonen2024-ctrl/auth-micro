# Helm Charts for Auth Service

This directory contains the Helm charts for deploying the Auth Service in a Kubernetes environment. Helm is a package manager for Kubernetes that allows you to define, install, and manage Kubernetes applications.

## Chart Structure

- **Chart.yaml**: Contains metadata about the chart, including its name, version, and dependencies.
- **values.yaml**: Default configuration values for the chart. You can override these values during installation.
- **templates/**: Contains Kubernetes manifest templates that Helm will render into valid Kubernetes resources.

## Installation

To install the Auth Service chart, use the following command:

```bash
helm install auth-service ./auth-service
```

You can customize the installation by providing your own `values.yaml` file:

```bash
helm install auth-service ./auth-service -f custom-values.yaml
```

## Upgrading

To upgrade the Auth Service chart, use:

```bash
helm upgrade auth-service ./auth-service
```

## Uninstalling

To uninstall the Auth Service chart, run:

```bash
helm uninstall auth-service
```

## Notes

- Ensure that your Kubernetes cluster is up and running before installing the chart.
- Review the `values.yaml` file for configurable parameters specific to the Auth Service.
- For more information on Helm, visit the [Helm documentation](https://helm.sh/docs/).