import React, { useEffect, useState } from 'react';
import { Card, Row, Col, Statistic, Typography, Alert, Spin } from 'antd';
import {
  ExclamationCircleOutlined,
  CheckCircleOutlined,
  ClockCircleOutlined,
  WarningOutlined,
} from '@ant-design/icons';
import { DashboardStatsResponse } from '../types';
// import apiClient from '../services/api';

const { Title } = Typography;

/**
 * Health & Safety Dashboard
 * Displays key metrics and compliance overview
 */
const Dashboard: React.FC = () => {
  const [loading, setLoading] = useState(true);
  const [stats, setStats] = useState<DashboardStatsResponse | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    fetchDashboardStats();
  }, []);

  const fetchDashboardStats = async () => {
    try {
      setLoading(true);
      // TODO: Implement dashboard API endpoint
      // const response = await apiClient.get<DashboardStatsResponse>('/api/healthsafety/dashboard');
      // setStats(response.data);
      
      // Mock data for now
      setStats({
        openIncidents: 3,
        overdueActions: 5,
        upcomingReviews: 12,
        trainingExpiringSoon: 8,
        highRiskAssessments: 2,
        riddorIncidentsThisYear: 1,
        complianceScore: 87,
      });
    } catch (err) {
      setError('Failed to load dashboard data');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  if (loading) {
    return (
      <div style={{ textAlign: 'center', padding: '50px' }}>
        <Spin size="large" />
      </div>
    );
  }

  if (error) {
    return <Alert message="Error" description={error} type="error" showIcon />;
  }

  return (
    <div style={{ padding: '24px' }}>
      <Title level={2}>Health & Safety Dashboard</Title>

      {/* Compliance Score */}
      <Row gutter={16} style={{ marginBottom: '24px' }}>
        <Col span={24}>
          <Card>
            <Statistic
              title="Overall Compliance Score"
              value={stats?.complianceScore}
              suffix="%"
              valueStyle={{
                color: (stats?.complianceScore ?? 0) >= 80 ? '#3f8600' : '#cf1322',
              }}
              prefix={
                (stats?.complianceScore ?? 0) >= 80 ? (
                  <CheckCircleOutlined />
                ) : (
                  <WarningOutlined />
                )
              }
            />
          </Card>
        </Col>
      </Row>

      {/* Key Metrics */}
      <Row gutter={16} style={{ marginBottom: '24px' }}>
        <Col xs={24} sm={12} lg={6}>
          <Card>
            <Statistic
              title="Open Incidents"
              value={stats?.openIncidents}
              valueStyle={{ color: stats?.openIncidents ? '#cf1322' : '#3f8600' }}
              prefix={<ExclamationCircleOutlined />}
            />
          </Card>
        </Col>
        <Col xs={24} sm={12} lg={6}>
          <Card>
            <Statistic
              title="Overdue Actions"
              value={stats?.overdueActions}
              valueStyle={{ color: stats?.overdueActions ? '#cf1322' : '#3f8600' }}
              prefix={<WarningOutlined />}
            />
          </Card>
        </Col>
        <Col xs={24} sm={12} lg={6}>
          <Card>
            <Statistic
              title="Upcoming Reviews"
              value={stats?.upcomingReviews}
              valueStyle={{ color: '#1890ff' }}
              prefix={<ClockCircleOutlined />}
            />
          </Card>
        </Col>
        <Col xs={24} sm={12} lg={6}>
          <Card>
            <Statistic
              title="Training Expiring Soon"
              value={stats?.trainingExpiringSoon}
              valueStyle={{ color: stats?.trainingExpiringSoon ? '#faad14' : '#3f8600' }}
              prefix={<ClockCircleOutlined />}
            />
          </Card>
        </Col>
      </Row>

      {/* Risk & Compliance */}
      <Row gutter={16}>
        <Col xs={24} sm={12}>
          <Card>
            <Statistic
              title="High Risk Assessments"
              value={stats?.highRiskAssessments}
              valueStyle={{ color: stats?.highRiskAssessments ? '#cf1322' : '#3f8600' }}
              prefix={<WarningOutlined />}
            />
          </Card>
        </Col>
        <Col xs={24} sm={12}>
          <Card>
            <Statistic
              title="RIDDOR Incidents This Year"
              value={stats?.riddorIncidentsThisYear}
              valueStyle={{ color: stats?.riddorIncidentsThisYear ? '#cf1322' : '#3f8600' }}
              prefix={<ExclamationCircleOutlined />}
            />
          </Card>
        </Col>
      </Row>
    </div>
  );
};

export default Dashboard;
