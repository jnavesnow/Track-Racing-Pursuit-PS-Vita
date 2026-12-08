using System;
using UnityEngine;

[Serializable]
public class ParticleEffectInstanceManager
{
	private EffectManager m_effect_manager_handle;

	private float m_duration;

	private float m_delay;

	private Mesh m_letter_mesh;

	private Vector3 m_position_offset;

	private bool m_follow_mesh;

	private bool m_active;

	private Transform m_transform;

	public bool Update(float delta_time)
	{
		if (!m_active)
		{
			if (m_delay > 0f)
			{
				m_delay -= delta_time;
				if (m_delay < 0f)
				{
					m_delay = 0f;
				}
				return false;
			}
			m_active = true;
		}
		if (m_follow_mesh)
		{
			m_letter_mesh.RecalculateNormals();
			if (!m_letter_mesh.normals[0].Equals(Vector3.zero))
			{
				Quaternion quaternion = Quaternion.LookRotation(m_letter_mesh.normals[0], (!m_letter_mesh.vertices[1].Equals(m_letter_mesh.vertices[2])) ? (m_letter_mesh.vertices[1] - m_letter_mesh.vertices[2]) : Vector3.forward);
				m_transform.position = m_effect_manager_handle.m_transform.position + quaternion * m_position_offset + (m_letter_mesh.vertices[0] + m_letter_mesh.vertices[1] + m_letter_mesh.vertices[2] + m_letter_mesh.vertices[3]) / 4f;
				m_transform.rotation = quaternion;
			}
			else
			{
				m_transform.position = m_effect_manager_handle.m_transform.position + m_position_offset + (m_letter_mesh.vertices[0] + m_letter_mesh.vertices[1] + m_letter_mesh.vertices[2] + m_letter_mesh.vertices[3]) / 4f;
			}
		}
		m_duration -= delta_time;
		if (m_duration > 0f)
		{
			return false;
		}
		return true;
	}

	public void Stop(bool force_stop)
	{
	}
}
