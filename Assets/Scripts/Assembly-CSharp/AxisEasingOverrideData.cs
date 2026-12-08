using System;

[Serializable]
public class AxisEasingOverrideData
{
	public bool m_override_default;

	public EasingEquation m_x_ease;

	public EasingEquation m_y_ease;

	public EasingEquation m_z_ease;

	public AxisEasingOverrideData Clone()
	{
		return new AxisEasingOverrideData
		{
			m_override_default = m_override_default,
			m_x_ease = m_x_ease,
			m_y_ease = m_y_ease,
			m_z_ease = m_z_ease
		};
	}
}
