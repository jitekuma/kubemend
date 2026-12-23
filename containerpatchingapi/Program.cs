using k8s;
using clustercontainerpatchingapi.KubernetesStorage;
using clustercontainerpatchingapi.Storage;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

/*var kubeConfigPath = builder.Configuration["KubeConfigPath"]
    ?? builder.Configuration["Kubernetes:KubeConfigPath"]

if (string.IsNullOrWhiteSpace(kubeConfigPath))
{
    throw new InvalidOperationException(
        "A Kubernetes kubeconfig path must be configured with KubeConfigPath or Kubernetes:KubeConfigPath.");
}

var kubeConfigFile = new FileInfo(kubeConfigPath);
if (!kubeConfigFile.Exists)
{
    throw new FileNotFoundException("The configured Kubernetes kubeconfig file was not found.", kubeConfigPath);
}

var kubernetesConfiguration =
    KubernetesClientConfiguration.BuildConfigFromConfigFile(
        kubeConfigFile,
        currentContext: null,
        masterUrl: null,
        useRelativePaths: true);*/
 var kubernetesConfiguration = KubernetesClientConfiguration.InClusterConfig();

builder.Services.AddSingleton<IKubernetes>(new Kubernetes(kubernetesConfiguration));
builder.Services.AddSingleton<IStorage, KubernetesStorage>();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

app.Run();
