import React, { useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import {
  Card,
  Descriptions,
  Button,
  Space,
  Tag,
  Typography,
  Table,
  Alert,
  Spin,
  Modal,
  message,
} from 'antd';
import {
  ArrowLeftOutlined,
  EditOutlined,
  CheckOutlined,
  CopyOutlined,
  DeleteOutlined,
} from '@ant-design/icons';
import type { ColumnsType } from 'antd/es/table';
import dayjs from 'dayjs';
import { riskAssessmentService } from '../services/riskAssessmentService';
import {
  RiskAssessmentResponse,
  RiskAssessmentHazardResponse,
  RiskAssessmentControlResponse,
  RiskAssessmentStatus,
  ControlType,
  ControlStatus,
} from '../types';

const { Title } = Typography;

/**
 * Risk Assessment detail page
 */
const RiskAssessmentDetail: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [loading, setLoading] = useState(true);
  const [data, setData] = useState<RiskAssessmentResponse | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (id) {
      fetchData();
    }
  }, [id]);

  const fetchData = async () => {
    try {
      setLoading(true);
      setError(null);
      const response = await riskAssessmentService.getRiskAssessment(id!);
      setData(response.data);
    } catch (err) {
      setError('Failed to load risk assessment');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const handleApprove = async () => {
    Modal.confirm({
      title: 'Approve Risk Assessment',
      content: 'Are you sure you want to approve this risk assessment?',
      onOk: async () => {
        try {
          await riskAssessmentService.approveRiskAssessment(id!);
          message.success('Risk assessment approved');
          fetchData();
        } catch (err) {
          message.error('Failed to approve risk assessment');
          console.error(err);
        }
      },
    });
  };

  const handleCreateVersion = async () => {
    Modal.confirm({
      title: 'Create New Version',
      content: 'This will archive the current version and create a new draft. Continue?',
      onOk: async () => {
        try {
          const response = await riskAssessmentService.createNewVersion(id!);
          message.success('New version created');
          navigate(`/healthsafety/risk-assessments/${response.data.id}`);
        } catch (err) {
          message.error('Failed to create new version');
          console.error(err);
        }
      },
    });
  };

  const handleDelete = async () => {
    Modal.confirm({
      title: 'Delete Risk Assessment',
      content: 'Are you sure you want to delete this risk assessment? This action cannot be undone.',
      okText: 'Delete',
      okType: 'danger',
      onOk: async () => {
        try {
          await riskAssessmentService.deleteRiskAssessment(id!);
          message.success('Risk assessment deleted');
          navigate('/healthsafety/risk-assessments');
        } catch (err) {
          message.error('Failed to delete risk assessment');
          console.error(err);
        }
      },
    });
  };

  const getRiskColor = (rating: number): string => {
    if (rating >= 15) return 'red';
    if (rating >= 8) return 'orange';
    if (rating >= 4) return 'gold';
    return 'green';
  };

  const getControlTypeText = (type: ControlType): string => {
    switch (type) {
      case ControlType.Elimination:
        return 'Elimination';
      case ControlType.Substitution:
        return 'Substitution';
      case ControlType.Engineering:
        return 'Engineering';
      case ControlType.Administrative:
        return 'Administrative';
      case ControlType.PPE:
        return 'PPE';
      default:
        return 'Unknown';
    }
  };

  const getControlStatusColor = (status: ControlStatus): string => {
    switch (status) {
      case ControlStatus.Planned:
        return 'default';
      case ControlStatus.InProgress:
        return 'processing';
      case ControlStatus.Implemented:
        return 'success';
      case ControlStatus.Verified:
        return 'success';
      case ControlStatus.Overdue:
        return 'error';
      default:
        return 'default';
    }
  };

  const hazardColumns: ColumnsType<RiskAssessmentHazardResponse> = [
    {
      title: 'Hazard Description',
      dataIndex: 'hazardDescription',
      key: 'hazardDescription',
    },
    {
      title: 'Who At Risk',
      dataIndex: 'whoAtRisk',
      key: 'whoAtRisk',
    },
    {
      title: 'Initial Risk',
      key: 'initialRisk',
      render: (_, record) => (
        <Space>
          <span>L: {record.likelihood}</span>
          <span>S: {record.severity}</span>
          <Tag color={getRiskColor(record.riskRating)}>Rating: {record.riskRating}</Tag>
        </Space>
      ),
    },
    {
      title: 'Residual Risk',
      key: 'residualRisk',
      render: (_, record) =>
        record.residualLikelihood && record.residualSeverity ? (
          <Space>
            <span>L: {record.residualLikelihood}</span>
            <span>S: {record.residualSeverity}</span>
            <Tag color={getRiskColor(record.residualRiskRating!)}>
              Rating: {record.residualRiskRating}
            </Tag>
          </Space>
        ) : (
          '-'
        ),
    },
  ];

  const controlColumns: ColumnsType<RiskAssessmentControlResponse> = [
    {
      title: 'Control Measure',
      dataIndex: 'controlMeasure',
      key: 'controlMeasure',
    },
    {
      title: 'Type',
      dataIndex: 'type',
      key: 'type',
      render: (type: ControlType) => getControlTypeText(type),
    },
    {
      title: 'Status',
      dataIndex: 'status',
      key: 'status',
      render: (status: ControlStatus) => (
        <Tag color={getControlStatusColor(status)}>{ControlStatus[status]}</Tag>
      ),
    },
    {
      title: 'Owner',
      dataIndex: 'ownerName',
      key: 'ownerName',
      render: (name?: string) => name || '-',
    },
    {
      title: 'Due Date',
      dataIndex: 'dueDate',
      key: 'dueDate',
      render: (date?: string) => (date ? dayjs(date).format('DD/MM/YYYY') : '-'),
    },
  ];

  if (loading) {
    return (
      <div style={{ textAlign: 'center', padding: '50px' }}>
        <Spin size="large" />
      </div>
    );
  }

  if (error || !data) {
    return <Alert message="Error" description={error || 'Not found'} type="error" showIcon />;
  }

  return (
    <div style={{ padding: '24px' }}>
      <Button
        icon={<ArrowLeftOutlined />}
        onClick={() => navigate('/healthsafety/risk-assessments')}
        style={{ marginBottom: '16px' }}
      >
        Back to List
      </Button>

      <Card
        title={<Title level={3}>{data.title}</Title>}
        extra={
          <Space>
            <Button icon={<EditOutlined />} onClick={() => navigate(`/healthsafety/risk-assessments/${id}/edit`)}>
              Edit
            </Button>
            {data.status === RiskAssessmentStatus.PendingReview && (
              <Button type="primary" icon={<CheckOutlined />} onClick={handleApprove}>
                Approve
              </Button>
            )}
            {data.status === RiskAssessmentStatus.Approved && (
              <Button icon={<CopyOutlined />} onClick={handleCreateVersion}>
                Create New Version
              </Button>
            )}
            <Button danger icon={<DeleteOutlined />} onClick={handleDelete}>
              Delete
            </Button>
          </Space>
        }
      >
        <Descriptions bordered column={2}>
          <Descriptions.Item label="Reference Number">{data.referenceNumber || '-'}</Descriptions.Item>
          <Descriptions.Item label="Version">{data.version}</Descriptions.Item>
          <Descriptions.Item label="Status">
            <Tag color={data.status === RiskAssessmentStatus.Approved ? 'success' : 'processing'}>
              {RiskAssessmentStatus[data.status]}
            </Tag>
          </Descriptions.Item>
          <Descriptions.Item label="Type">{data.type}</Descriptions.Item>
          <Descriptions.Item label="Assessor">{data.assessorName}</Descriptions.Item>
          <Descriptions.Item label="Reviewer">{data.reviewerName || '-'}</Descriptions.Item>
          <Descriptions.Item label="Department">{data.departmentName || '-'}</Descriptions.Item>
          <Descriptions.Item label="Location">{data.location || '-'}</Descriptions.Item>
          <Descriptions.Item label="Assessment Date">
            {dayjs(data.assessmentDate).format('DD/MM/YYYY')}
          </Descriptions.Item>
          <Descriptions.Item label="Review Date">
            {data.reviewDate ? dayjs(data.reviewDate).format('DD/MM/YYYY') : '-'}
          </Descriptions.Item>
          <Descriptions.Item label="Next Review Date">
            {data.nextReviewDate ? dayjs(data.nextReviewDate).format('DD/MM/YYYY') : '-'}
          </Descriptions.Item>
          <Descriptions.Item label="Created">
            {dayjs(data.createdAt).format('DD/MM/YYYY HH:mm')}
          </Descriptions.Item>
          <Descriptions.Item label="Description" span={2}>
            {data.description || '-'}
          </Descriptions.Item>
          <Descriptions.Item label="Notes" span={2}>
            {data.notes || '-'}
          </Descriptions.Item>
        </Descriptions>

        <Title level={4} style={{ marginTop: '24px' }}>
          Hazards
        </Title>
        <Table
          columns={hazardColumns}
          dataSource={data.hazards}
          rowKey="id"
          pagination={false}
        />

        <Title level={4} style={{ marginTop: '24px' }}>
          Control Measures
        </Title>
        <Table
          columns={controlColumns}
          dataSource={data.controls}
          rowKey="id"
          pagination={false}
        />
      </Card>
    </div>
  );
};

export default RiskAssessmentDetail;
