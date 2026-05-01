using Code.Player;
using Reflex.Core;
using UnityEngine;
using UnityEngine.Serialization;

public class MainGameInstaller : MonoBehaviour, IInstaller
{
    [SerializeField] private PlayerInfo m_playerInfo;
    public void InstallBindings(ContainerBuilder builder)
    {
        builder.RegisterValue(m_playerInfo);
    }
}